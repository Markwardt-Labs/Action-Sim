shader_type spatial;
render_mode unshaded, cull_back, depth_draw_always, shadows_disabled;

#include "res://Shaders/Painted.gdshaderinc"
#include "res://Shaders/Place.gdshaderinc"

// Water that has let go of the mere and hangs in the air as a globe: it swells and sinks, shows what is behind it upside down, and has a bright rim and one highlight, as such things are painted.
uniform sampler2D screen : hint_screen_texture, filter_linear, repeat_disable;
uniform vec3 body : source_color = vec3(0.36, 0.6, 0.66);
uniform vec3 daylight : source_color = vec3(1.0);
uniform vec3 sky_high : source_color = vec3(0.6, 0.75, 0.85);

varying vec3 world;
varying vec3 middle;

void vertex() {
	middle = MODEL_MATRIX[3].xyz;
	float size = length(MODEL_MATRIX[0].xyz);
	float wave = sin(TIME * 0.9 + VERTEX.y * 3.0 + middle.x) * 0.045 + sin(TIME * 1.3 + VERTEX.x * 4.0 + middle.z) * 0.035;
	VERTEX *= vec3(1.0 + wave, 1.0 - wave * 0.8, 1.0 + wave * 0.6);
	float rise = sin(TIME * 0.23 + middle.x * 0.7 + middle.z) * 0.35;
	VERTEX.y += rise / max(size, 0.4);
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	middle.y += rise;
}

void fragment() {
	vec3 normal = normalize(NORMAL);
	float facing = clamp(dot(normal, VIEW), 0.0, 1.0);
	vec2 bend = normal.xy * vec2(-1.0, 1.0) * pow(1.0 - facing, 1.2) * 0.42;
	vec3 away = normalize(world - middle);
	vec2 through = SCREEN_UV - normal.xy * vec2(1.0, -1.0) * 0.05 * facing;
	vec3 behind = texture(screen, clamp(through + bend, vec2(0.002), vec2(0.998))).rgb;
	float swirl = texture(noise, away.xz * 0.35 + away.y * 0.2 + vec2(TIME * 0.012, 0.0)).r;
	vec3 color = mix(behind, body * daylight, 0.24 + 0.26 * swirl);
	color *= 0.78 + 0.34 * smoothstep(-0.9, 0.7, away.y);
	float rim = pow(1.0 - facing, 2.6);
	color = mix(color, sky_high * 1.05, rim * 0.75);
	float spot = smoothstep(0.955, 0.985, dot(away, normalize(normalize(CAMERA_POSITION_WORLD - world) + vec3(-0.35, 0.75, 0.2))));
	float low = smoothstep(0.55, 0.9, dot(away, normalize(normalize(CAMERA_POSITION_WORLD - world) * 0.5 + vec3(0.4, -0.8, 0.0)))) * 0.25;
	color += (vec3(1.0) * spot * 0.55 + sky_high * low) * daylight;
	vec4 haze = left(world, CAMERA_POSITION_WORLD, mist(world, CAMERA_POSITION_WORLD));

	if (haze.a < 0.0) {
		discard;
	}

	ALBEDO = mix(color, haze.rgb, haze.a);
	FOG = vec4(0.0);
}
