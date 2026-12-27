shader_type spatial;
render_mode cull_back, ambient_light_disabled, world_vertex_coords;

#include "res://Shaders/Painted.gdshaderinc"
#include "res://Shaders/Place.gdshaderinc"
#include "res://Shaders/Span.gdshaderinc"

// Everything built in a place: a picture out of a stack that says how a color changes and how much light is painted on, over a color of its own.
uniform sampler2DArray pictures : filter_linear_mipmap_anisotropic, repeat_enable;
uniform float depth = 0.62;

varying vec3 world;
varying flat float layer;
varying float trait;
varying float upward;
varying vec2 there;

void vertex() {
	world = VERTEX;
	layer = UV2.x;
	trait = UV2.y;
	upward = NORMAL.y;

	if (trait < 0.0) {
		world = blown(world, -trait, 0.0);
	}

	there = span.z > 0.0 ? spanned(MODEL_MATRIX[3].xyz) : vec2(1.0);
	VERTEX = there.x * there.y > 0.0 ? folded(world) : vec3(0.0);
}

void fragment() {
	if (span.z > 0.0 && absent(there, FRAGCOORD.xy)) {
		discard;
	}

	// The dark inside of a crown opens as wide as the leaves around it, but what has fallen from it stays on the ground.
	float room = layer > 13.5 && layer < 14.5 ? 1.8 * smoothstep(-0.6, 0.4, world.y - eye_goal.y) : 0.0;

	if (!IN_SHADOW_PASS && parted(folding.x > 0.001 ? folded(world) : world, FRAGCOORD.xy, room)) {
		discard;
	}

	vec4 painting = texture(pictures, vec3(UV, layer));
	float broad = texture(noise, world.xz * 0.11 + world.y * vec2(0.07, 0.13)).r * 2.0 - 1.0;
	float light = (COLOR.a - 0.5) * 2.0 + (painting.a - 0.5) * 2.0 + 0.3 * broad + 0.14 * max(upward, 0.0) - 0.38 * max(-upward, 0.0);
	light -= 0.22 * pow(1.0 - clamp(dot(normalize(NORMAL), VIEW), 0.0, 1.0), 2.5) + clouded(world) * 0.36;
	// The pale stripes of a cloth stay pale, whatever color the others have.
	float pale = layer > 19.5 && layer < 20.5 ? smoothstep(0.62, 0.86, painting.r) : 0.0;
	vec3 color = drained(painted(linear(mix(COLOR.rgb * painting.rgb * 2.0, vec3(0.86, 0.8, 0.69), pale)), light));

	// Glass shines from inside once the lamps are lit, brighter below, where they stand. Embers, whose trait is above three, always do.
	float shine = trait > 3.0 ? (trait - 3.0) * (0.92 + 0.08 * sin(TIME * 7.0 + world.x * 3.0) * sin(TIME * 11.3 + world.z * 5.0)) : max(trait, 0.0) * lamps;
	// Colored paper shines in its own color, most where one looks straight at it.
	float facing = clamp(dot(normalize(NORMAL), VIEW), 0.0, 1.0);
	vec3 glass = layer < 0.5 ? linear(COLOR.rgb) * (0.42 + 0.8 * facing) * (0.93 + 0.12 * sin(UV.y * 340.0)) : lamp_color * vec3(1.0, 1.0 + 0.16 * broad, 1.0 + 0.4 * broad) * 0.86;
	// Behind a window it is brightest where the table with the lamp is, and curtains hang on both sides.
	if (layer > 21.5 && layer < 22.5) {
		float aside = abs(fract(UV.x) - 0.5);
		float drape = smoothstep(0.27, 0.33, aside + 0.05 * fract(UV.y) - 0.025);
		glass *= mix(vec3(0.6 + 0.55 * smoothstep(0.0, 0.8, fract(UV.y))) * mix(1.0, 0.82, aside * 2.0), vec3(0.62, 0.42, 0.34) * (0.85 + 0.3 * sin(UV.x * 95.0)), drape);
	}

	ALBEDO = mix(color, glass * 0.3, min(shine, 1.0) * 0.7);
	EMISSION = glass * shine * (0.35 + 1.3 * painting.a);

	// A trait between two and three is the pane of a window seen from inside: the sky over the hills, as bright as it is out there, and a streak of light on the glass.
	if (trait > 2.0 && trait < 3.0) {
		vec3 way = normalize(world - CAMERA_POSITION_WORLD);
		// Whether one stands on tiptoe or sits below it, a window shows more sky than ground.
		way.y = way.y * 0.35 + (0.42 - UV.y) * 0.42;
		float round = atan(way.x, way.z);
		float hills = 0.05 + 0.13 * texture(noise, vec2(round * 0.35, 0.3)).r;
		float woods = -0.03 + 0.12 * texture(noise, vec2(round * 0.9, 0.7)).r + 0.02 * texture(noise, vec2(round * 7.0, 0.1)).r;
		vec3 view = mix(air(way), air_low * vec3(0.62, 0.72, 0.7), smoothstep(-0.006, 0.006, hills - way.y));
		view = mix(view, air_low * vec3(0.4, 0.5, 0.32) * (0.85 + 0.4 * texture(noise, way.xz * 1.7 / max(abs(way.y), 0.12)).r), smoothstep(-0.008, 0.008, woods - way.y));
		float streak = smoothstep(0.1, 0.0, abs(UV.x - UV.y * 0.5 - 0.2)) + 0.6 * smoothstep(0.035, 0.0, abs(UV.x - UV.y * 0.5 - 0.42));
		ALBEDO = vec3(0.0);
		EMISSION = drained(view * (0.9 + 0.13 * streak) + lamp_color * lamps * 0.03);
	}

	ROUGHNESS = 1.0;
	SPECULAR = 0.0;
	FOG = left(world, CAMERA_POSITION_WORLD, mist(world, CAMERA_POSITION_WORLD));

	if (FOG.a < 0.0) {
		discard;
	}
}

void light() {
	float facing = dot(NORMAL, LIGHT);

	if (LIGHT_IS_DIRECTIONAL) {
		float lit = smoothstep(-0.45, 0.7, facing) * smoothstep(0.1, 0.9, ATTENUATION);
		DIFFUSE_LIGHT += sunlit(ALBEDO, lit, depth) * LIGHT_COLOR / PI;
	} else {
		DIFFUSE_LIGHT += smoothstep(-0.25, 0.5, facing) * ATTENUATION * LIGHT_COLOR / PI;
	}
}
