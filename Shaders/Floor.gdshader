shader_type spatial;
render_mode cull_back, ambient_light_disabled;

#include "res://Shaders/Painted.gdshaderinc"

// The paving of an arena, painted from rings and spokes around its middle rather than from a picture. The stones are worn round at their edges, which catch the light on one side and lie in shade on the other.
uniform float radius = 19.0;
uniform float rings = 8.0;
uniform float core = 1.0;
uniform vec4 stone_a : source_color = vec4(0.74, 0.63, 0.52, 1.0);
uniform vec4 stone_b : source_color = vec4(0.64, 0.56, 0.6, 1.0);
uniform vec4 stone_c : source_color = vec4(0.5, 0.53, 0.66, 1.0);
uniform vec4 slab : source_color = vec4(0.42, 0.44, 0.6, 1.0);
uniform vec4 inlay : source_color = vec4(0.86, 0.64, 0.3, 1.0);
uniform vec4 glow : source_color = vec4(0.3, 0.95, 0.9, 1.0);
uniform float depth = 0.62;
uniform float pulse = 0.0;
uniform sampler2D noise : repeat_enable, filter_linear_mipmap;
global uniform float weather_life;

varying vec3 place;

const vec2 TOWARD_LIGHT = vec2(-0.633, 0.774);

float hash(vec2 cell) {
	return fract(sin(dot(cell, vec2(127.1, 311.7))) * 43758.5453);
}

float bell(float distance) {
	return exp(-distance * distance);
}

void vertex() {
	place = VERTEX;
}

void fragment() {
	vec2 ground = place.xz;
	float reach = length(ground);
	float turn = atan(ground.y, ground.x);
	vec2 outward = ground / max(reach, 0.001);
	vec2 around = vec2(-outward.y, outward.x);
	float blur = length(fwidth(ground));
	float blotch = texture(noise, ground * 0.045).r * 2.0 - 1.0;
	float stain = texture(noise, ground * 0.19 + 0.37).r * 2.0 - 1.0;
	float speck = texture(noise, ground * 0.9).r * 2.0 - 1.0;
	float light = 0.34 * blotch + 0.22 * stain + 0.14 * speck;

	// Every ring has six stones more than the one inside of it. They are counted around once, or the stone where the angle starts anew would be two.
	float width = radius / rings;
	float ring = floor(reach / width);
	float count = 6.0 * (ring + 1.0);
	float slice = (turn / TAU + 0.5 + ring * 0.37) * count;
	float stone = mod(floor(slice), count);
	float tile = hash(vec2(ring, stone));
	vec3 color = tile < 0.42 ? stone_a.rgb : tile < 0.76 ? stone_b.rgb : stone_c.rgb;
	light += 0.24 * (hash(vec2(stone + 3.0, ring + 9.0)) - 0.5);
	vec2 within = vec2(fract(reach / width) - 0.5, fract(slice) - 0.5);
	vec2 apart = vec2((0.5 - abs(within.x)) * width, (0.5 - abs(within.y)) / count * TAU * max(reach, 0.2));
	float edge = min(apart.x, apart.y);
	vec2 side = apart.x < apart.y ? outward * sign(within.x) : around * sign(within.y);
	float soft = 0.05 + blur;
	light += dot(side, TOWARD_LIGHT) * 0.42 * bell((edge - 0.09) / soft);
	light -= 0.95 * bell(edge / (0.034 + blur * 0.6));
	light -= 0.12 * bell(edge / 0.3);

	// The slab in the middle carries a star of eight points, each folded along its middle, and a ring of chevrons that run around it.
	float center = reach / core;
	float fine = blur / core;
	float disc = smoothstep(4.95 + fine, 4.95 - fine, center);
	float level = 0.4 * blotch + 0.26 * stain + 0.16 * speck - 0.3 * bell((center - 4.95) / 0.3);
	vec3 plate = slab.rgb;
	float points = fract(turn / TAU * 4.0 + 0.5) - 0.5;
	float between = fract(turn / TAU * 4.0) - 0.5;
	float long_point = (1.0 - abs(points) * 2.0) * 4.0 - center;
	float short_point = (1.0 - abs(between) * 2.0) * 2.5 - center;
	float fold = long_point > 0.0 ? points : between;
	float star = max(long_point, short_point);
	float shape = smoothstep(-fine, fine, star);
	level -= 0.5 * bell(star / 0.1) * (1.0 - shape);
	plate = mix(plate, inlay.rgb, shape);
	level = mix(level, 0.2 * stain + 0.12 * speck + 0.4 * sign(fold) * dot(around, TOWARD_LIGHT) + 0.5 * bell(fold * center / 0.05) - 0.35 * bell(star / 0.05), shape);
	float march = fract(turn / TAU * 40.0) - 0.5;
	float bar = abs(fract((march + abs(center - 4.42) * 1.5) * 2.0) - 0.5) - 0.2;
	float band = 0.2 - abs(center - 4.42);
	float chevron = smoothstep(-0.04 - fine, 0.04 + fine, -bar) * smoothstep(-fine, fine, band);
	plate = mix(plate, inlay.rgb, chevron * 0.85);
	float lines = bell((abs(center - 4.42) - 0.3) / (0.03 + fine * 0.5));
	plate = mix(plate, inlay.rgb, lines);
	color = mix(color, plate, disc);
	light = mix(light, level, disc);
	light -= 0.9 * bell((center - 4.95) / (0.05 + fine * 0.6));

	// A band of metal runs along the wall.
	float trim = smoothstep(radius - 1.05 - blur, radius - 1.05 + blur, reach);
	color = mix(color, inlay.rgb * 0.92, trim);
	light = mix(light, 0.2 * blotch + 0.2 * stain + 0.3 * bell((reach - radius + 0.75) / 0.12) - 0.5 * bell((fract(turn / TAU * floor(radius * 2.4)) - 0.5) * reach * 0.13 / (0.05 + blur)), trim);
	light -= 0.9 * bell((reach - radius + 1.05) / (0.05 + blur * 0.6)) + 0.55 * smoothstep(radius - 0.55, radius, reach);

	// Now and then a cloud passes before the low sun.
	float puff = texture(noise, ground * 0.011 + vec2(TIME * 0.009, TIME * 0.004)).r;
	light -= smoothstep(0.5, 0.66, puff) * 0.24 * weather_life;

	float far = min(abs(reach - width * floor(rings * 0.375)), abs(reach - width * floor(rings * 0.75)));
	float channel = smoothstep(0.09 + blur, 0.05, far);
	light -= 0.4 * bell(far / 0.2);
	float shimmer = 0.55 + 0.45 * sin(TIME * 1.4 - reach * 0.9 + turn * 2.0);
	float halo = bell(far / 0.32) * 0.16;
	ALBEDO = mix(painted(color, light), glow.rgb * 0.35, channel);
	EMISSION = glow.rgb * (channel + halo) * (0.7 + shimmer * 0.8 + pulse * 2.0);
	ROUGHNESS = 1.0;
	SPECULAR = 0.0;
}

void light() {
	if (LIGHT_IS_DIRECTIONAL) {
		float lit = smoothstep(-0.1, 0.5, dot(NORMAL, LIGHT)) * smoothstep(0.05, 0.95, ATTENUATION);
		DIFFUSE_LIGHT += sunlit(ALBEDO, lit, depth) * LIGHT_COLOR / PI;
	} else {
		DIFFUSE_LIGHT += smoothstep(-0.1, 0.35, dot(NORMAL, LIGHT)) * ATTENUATION * LIGHT_COLOR / PI;
	}
}
