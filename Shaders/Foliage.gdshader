shader_type spatial;
render_mode cull_disabled, ambient_light_disabled, world_vertex_coords, alpha_to_coverage;

#include "res://Shaders/Painted.gdshaderinc"
#include "res://Shaders/Place.gdshaderinc"
#include "res://Shaders/Leafy.gdshaderinc"
#include "res://Shaders/Span.gdshaderinc"
#include "res://Shaders/Meadow.gdshaderinc"

// Leaves, grass and reeds: cards cut out along what is painted on them. All cards of a crown face away from its middle, so that it is lit as one. The custom data of grass holds which spray it shows, how dry it stands and how much of its color it takes from the meadow.
uniform sampler2D sprays : filter_linear_mipmap_anisotropic, repeat_disable;

varying vec3 world;
varying vec3 tint;
varying vec2 there;

void vertex() {
	world = blown(VERTEX, UV2.y, UV2.x);
	tint = COLOR.rgb;
	there = vec2(1.0);
	sunny = 1.0;
	UV += INSTANCE_CUSTOM.xy;

	if (span.z > 0.0) {
		vec3 origin = MODEL_MATRIX[3].xyz;
		there = spanned(origin);
		// Whatever nobody gets near to has no finer version it would have to give way to.
		there.x = rooted < 0.5 && INSTANCE_CUSTOM.w > 0.5 ? 1.0 : there.x;

		if (rooted > 0.0) {
			// Grass sinks into the ground before it is gone, so that nobody sees it come.
			world = mix(origin + (world - origin) * vec3(1.0, 0.05, 1.0), world, there.x * there.y);
			tint = mix(tint, meadow(origin.xz, INSTANCE_CUSTOM.z, 0.5) * tint * 1.7, INSTANCE_CUSTOM.w);
			there = vec2(step(0.01, there.x * there.y));
		}
	}

	VERTEX = there.x * there.y > 0.0 ? folded(world) : vec3(0.0);
}

void fragment() {
	if (span.z > 0.0 && rooted < 0.5 && absent(there, FRAGCOORD.xy)) {
		discard;
	}

	vec4 leaf = texture(sprays, UV);
	// A leaf right in front of the eye would hide everything.
	ALPHA = covering(sprays, leaf.a, UV) * smoothstep(0.3, 0.9, -VERTEX.z);

	// The crowns of trees open wide, and the grass at one's feet stays.
	if (!IN_SHADOW_PASS && parted(world, FRAGCOORD.xy, 1.8 * smoothstep(-0.6, 0.4, world.y - eye_goal.y))) {
		discard;
	}

	ALPHA_SCISSOR_THRESHOLD = 0.42;
	ALPHA_ANTIALIASING_EDGE = 0.3;
	ALPHA_TEXTURE_COORDINATE = UV * vec2(textureSize(sprays, 0));
	float broad = texture(noise, world.xz * 0.07 + world.y * 0.05).r * 2.0 - 1.0;
	float light = (COLOR.a - 0.5) * 2.0 + (leaf.r - 0.5) * 1.7 + 0.2 * broad - clouded(world) * 0.36;

	// Gusts run over the grass, which shows its paler side where it bends.
	if (rooted > 0.0 && weather_life > 0.0) {
		float gust = texture(noise, world.xz * vec2(0.024, 0.038) - vec2(TIME * 0.045, TIME * 0.02)).r;
		light += smoothstep(0.52, 0.72, gust) * 0.3 * min(wind, 1.5);
	}
	ALBEDO = drained(painted(linear(leafy(leaf, tint)), light));
	NORMAL = FRONT_FACING ? NORMAL : -NORMAL;
	ROUGHNESS = 1.0;
	SPECULAR = 0.0;
	FOG = left(world, CAMERA_POSITION_WORLD, mist(world, CAMERA_POSITION_WORLD));

	if (FOG.a < 0.0) {
		discard;
	}
}
