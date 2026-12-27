#include "res://Shaders/Parted.gdshaderinc"

// What everything that stands in a place of the story has in common: the mist that takes it away in the distance and at the end of the world, the lamps, the wind, the colors that drain away and the land that folds.
uniform sampler2D noise : repeat_enable, filter_linear_mipmap;
uniform vec3 mist_color : source_color = vec3(0.86, 0.84, 0.86);
uniform vec3 mist_glow : source_color = vec3(1.0, 0.88, 0.7);
uniform vec3 mist_sun = vec3(0.0, 0.4, 0.9);
// How far one sees, the height at which the mist lies thickest, over how many meters it thins out above, and how much of it there is.
uniform vec4 mist_shape = vec4(210.0, 0.0, 22.0, 1.0);
// The least and the greatest X and Z of the world.
uniform vec4 border = vec4(-1000.0, -1000.0, 1000.0, 1000.0);
uniform float border_width = 50.0;
uniform float drain = 0.0;
uniform vec3 drain_shade : source_color = vec3(0.24, 0.22, 0.34);
uniform vec3 drain_light : source_color = vec3(0.8, 0.82, 0.78);
// How far the land is folded, west of which X, and how fast it breathes.
uniform vec2 folding = vec2(0.0, 0.0);
// The colors of the sky from its top down to the mist.
uniform vec3 air_top : source_color = vec3(0.4, 0.58, 0.78);
uniform vec3 air_middle : source_color = vec3(0.66, 0.78, 0.86);
uniform vec3 air_low : source_color = vec3(0.92, 0.9, 0.84);
uniform float lamps = 0.0;
uniform vec3 lamp_color : source_color = vec3(1.0, 0.72, 0.36);
uniform float wind = 1.0;
// How hard the ground shakes, which makes leaves tremble.
uniform float tremor = 0.0;
// How brightly the sun shines, and whether the player wants to see clouds pass before it.
uniform float sunshine = 0.0;
global uniform float weather_life;
// Where the mist opens, as X and Z, how far from there, and how far it has opened.
uniform vec4 opening = vec4(0.0, 0.0, 1.0, 0.0);
// How much of the world has been left behind for what lies between the worlds.
uniform float leaving = 0.0;

// How much of the shadow of a passing cloud lies here.
float clouded(vec3 world) {
	if (weather_life * sunshine < 0.01) {
		return 0.0;
	}

	vec2 at = world.xz * 0.0065 + vec2(TIME * 0.0062, TIME * 0.0027) * max(wind, 0.3);
	float puff = texture(noise, at).r * 0.75 + texture(noise, at * 2.9).r * 0.25;
	return smoothstep(0.55, 0.68, puff) * sunshine * weather_life;
}

vec3 linear(vec3 color) {
	return pow(max(color, vec3(0.0)), vec3(2.2));
}

vec3 drained(vec3 color) {
	float bright = pow(dot(color, vec3(0.3, 0.55, 0.15)), 0.4545);
	return mix(color, mix(drain_shade, drain_light, smoothstep(0.08, 0.92, bright)), drain);
}

// The color of the air that way, which is that of the sky behind it, so that what is far enough away is not there at all.
vec3 air(vec3 way) {
	vec3 color = mix(air_low, air_middle, smoothstep(0.0, 0.3, way.y));
	color = mix(color, air_top, smoothstep(0.18, 0.85, way.y));
	float toward = max(dot(way, mist_sun), 0.0);
	return mix(color, mix(mist_color, mist_glow, pow(toward, 5.0) * 0.7), smoothstep(0.17, 0.015, way.y));
}

// Rolls the land up beyond a line, like paper that has been wet, each lane of it a little differently.
vec3 folded(vec3 world) {
	// What lies further out than the mist lets one see stays rolled up with the last of the land.
	float beyond = min(folding.y - world.x, 135.0);

	if (folding.x < 0.001 || beyond <= 0.0) {
		return world;
	}

	float side = clamp(world.z, -150.0, 120.0);
	float lane = 1.0 + 0.3 * sin(side * 0.052 + 0.8) + 0.05 * sin(TIME * 0.5 + side * 0.09);
	float radius = 66.0 / (folding.x * lane + 0.02);
	float turn = beyond * beyond / (beyond + 46.0) / radius;
	float height = world.y;
	return vec3(folding.y - sin(turn) * (radius - height) - (beyond - beyond * beyond / (beyond + 46.0)) * cos(turn * 0.5), radius - cos(turn) * (radius - height) + 0.8 * folding.x * sin(beyond * 0.11 + TIME * 0.4) * smoothstep(10.0, 60.0, beyond), world.z + 6.0 * folding.x * sin(beyond * 0.03 + TIME * 0.12) * smoothstep(20.0, 90.0, beyond));
}

// Whether the mist has opened over a place. It parts from one spot outward, with a torn rim.
float opened(vec2 at, float drift) {
	if (opening.w <= 0.0) {
		return 0.0;
	}

	float reach = opening.z * opening.w;
	return smoothstep(reach + 12.0, reach * 0.62, length(at - opening.xy) + drift * 60.0) * smoothstep(0.0, 0.3, opening.w);
}

// What of a place is lost in the mist, as seen from an eye.
vec4 mist(vec3 world, vec3 eye) {
	vec3 path = (folding.x > 0.001 ? folded(world) : world) - eye;
	float far = length(path);
	vec3 way = path / max(far, 0.001);
	float drift = texture(noise, world.xz * 0.006 + vec2(TIME * 0.004, TIME * 0.0017)).r - 0.5;
	float low = exp(-max(min(world.y, eye.y + 30.0) - mist_shape.y, 0.0) / mist_shape.z);
	// What is rolled up over one's head hangs in clearer air, or nobody would see the lanes on it.
	float clear = mix(1.0, 1.7, folding.x * smoothstep(20.0, 80.0, folding.y - world.x));
	float thick = 1.0 - exp(-pow(far / (mist_shape.x * clear), 1.7) * mix(0.5, 1.0, low) * (1.0 + drift));
	float inside = min(min(world.x - border.x, border.z - world.x), min(world.z - border.y, border.w - world.z));
	float edge = smoothstep(border_width, 0.0, inside + drift * 34.0 - 4.0) * smoothstep(3.0, 24.0, far);
	edge = mix(edge, smoothstep(104.0, 133.0, folding.y - world.x), min(folding.x * 2.0, 1.0) * step(world.x, folding.y));
	float open = opened(world.xz, drift);
	float amount = 1.0 - (1.0 - thick * mist_shape.w * (1.0 - open * 0.8)) * (1.0 - edge * (1.0 - open));
	return vec4(air(way), clamp(amount, 0.0, 1.0));
}

// Takes the world away in shreds with a glowing rim as one leaves it, what is far off first. What is gone has less than no mist on it.
vec4 left(vec3 world, vec3 eye, vec4 haze) {
	if (leaving <= 0.0) {
		return haze;
	}

	float shreds = texture(noise, world.xz * 0.011 + world.y * 0.03).r * 0.62 + texture(noise, world.xz * 0.053 - world.y * 0.08).r * 0.38;
	float holds = clamp((shreds - 0.22) * 1.8, 0.0, 1.0) * 0.62 + exp(-length(world - eye) / 60.0) * 0.38 - smoothstep(0.02, 0.84, leaving) * 1.04 + 0.02;

	if (holds < 0.0) {
		return vec4(0.0, 0.0, 0.0, -1.0);
	}

	float rim = smoothstep(0.075, 0.0, holds);
	return vec4(mix(haze.rgb, mix(vec3(0.36, 0.12, 0.9), vec3(0.75, 0.9, 1.0), rim * rim), rim), max(haze.a, rim));
}

vec3 blown(vec3 world, float reach, float phase) {
	float gust = 0.55 + 0.45 * sin(TIME * 0.37 + world.x * 0.045 + world.z * 0.03);
	float swing = sin(TIME * 1.7 + world.x * 0.42 + world.z * 0.33 + phase * 6.0) * 0.7 + sin(TIME * 3.9 + world.x * 1.3 + phase * 11.0) * 0.3;
	return world + vec3(swing + gust * 0.6, -0.22 * abs(swing), swing * 0.5 + cos(TIME * 1.3 + world.z * 0.5) * 0.3) * reach * wind * gust + vec3(sin(TIME * 43.0 + phase * 31.0 + world.x), 0.4 * sin(TIME * 57.0 + phase * 17.0), cos(TIME * 37.0 + phase * 23.0 + world.z)) * min(reach, 0.5) * tremor * 0.55;
}
