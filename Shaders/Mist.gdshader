shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never, shadows_disabled;

#include "res://Shaders/Place.gdshaderinc"

// A bank of mist on a card that always faces the eye: torn at its edges, thin where something stands in it, and gone before one walks into it. The custom data of an instance holds what tells it from the others, how it drifts, how fast it rises and how thick it is.
uniform sampler2D depths : hint_depth_texture, filter_nearest, repeat_disable;
uniform float amount = 1.0;
// How much of the way up it climbs with time, for mist that pours into the sky.
uniform float pour = 0.0;
// How fast it climbs, how far the wind takes it on the way, and over how many meters it thins out in front of what stands in it.
uniform float pace = 1.0;
uniform float lean = 0.0;
uniform float softness = 7.0;

varying vec4 data;
// The color of its own that it has, and how little of it, for mist that is not that of the air.
varying vec4 dye;
varying vec3 middle;
varying float fading;

void vertex() {
	data = INSTANCE_CUSTOM;
	dye = vec4(linear(COLOR.rgb), COLOR.a);
	middle = MODEL_MATRIX[3].xyz;
	vec2 size = vec2(length(MODEL_MATRIX[0].xyz), length(MODEL_MATRIX[1].xyz));
	float climb = fract(TIME * data.z * 0.05 * pace + data.x) * step(0.001, data.z);
	middle.xz += vec2(sin(TIME * 0.05 * data.y + data.x * 6.0), cos(TIME * 0.037 * data.y + data.x * 9.0)) * 5.0 * min(softness, 5.0) * 0.2;
	middle.y += climb * data.z * 60.0 * pour;
	middle.xz += vec2(1.3, 0.7) * climb * climb * lean;
	fading = data.z > 0.0 ? smoothstep(0.0, 0.2, climb) * smoothstep(1.0, 0.5, climb) * pour : 1.0;
	size *= 1.0 + climb * (0.8 + lean * 0.5);
	// Where the mist opens the banks draw aside, one after the other.
	float open = opened(middle.xz, (data.x - 0.5) * 0.8);
	middle.xz += normalize(middle.xz - opening.xy + 0.001) * open * 26.0;
	fading *= (1.0 - open) * (1.0 - smoothstep(0.1, 0.7, leaving));
	vec4 center = VIEW_MATRIX * vec4(middle, 1.0);
	float away = -center.z;
	fading *= smoothstep(6.0, 24.0, away) * smoothstep(420.0, 260.0, away);
	center.xy += VERTEX.xy * size;
	POSITION = PROJECTION_MATRIX * center;
	VERTEX = center.xyz;
}

void fragment() {
	vec2 at = UV * 2.0 - 1.0;
	float shape = smoothstep(1.0, 0.1, length(at));
	float torn = texture(noise, UV * vec2(0.9, 0.42) + data.x * 7.0 + vec2(TIME * 0.006 * data.y, -TIME * 0.02 * data.z)).r * 0.65 + texture(noise, UV * vec2(2.1, 1.1) - data.x * 3.0 - vec2(TIME * 0.009, 0.0)).r * 0.35;
	float raw = texture(depths, SCREEN_UV).r;
	vec4 behind = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, raw, 1.0);
	float room = -behind.z / behind.w + VERTEX.z;
	ALPHA = clamp(shape * smoothstep(0.3, 0.72, torn + shape * 0.22) * data.w * amount * fading * smoothstep(0.0, softness, room), 0.0, 1.0);
	vec3 way = normalize(middle - CAMERA_POSITION_WORLD);
	ALBEDO = mix(mix(mix(mist_color, mist_glow, pow(max(dot(way, mist_sun), 0.0), 4.0) * 0.7), air(way), smoothstep(0.02, 0.3, way.y) * 0.75), vec3(1.0), 0.08 * (1.0 - at.y));
	// Far away it is of one color with the air. The fog of the engine would lie on a turned card unevenly.
	float far = 1.0 - exp(-pow(length(VERTEX) / (mist_shape.x * 0.5), 1.7));
	ALBEDO = mix(ALBEDO, air(way), far);
	ALBEDO = mix(mix(dye.rgb * (0.55 + 0.9 * torn), air(way), far * 0.3), ALBEDO, dye.a);
	FOG = vec4(0.0);
}
