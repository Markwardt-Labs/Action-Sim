shader_type spatial;
render_mode cull_back, ambient_light_disabled;

#include "res://Shaders/Painted.gdshaderinc"

// Scenery in one color a piece: lighter from above, worn at its edges, dark in its hollows and a little uneven all over, as if painted with a broad brush.
uniform vec4 albedo : source_color = vec4(1.0);
uniform float gloss = 0.0;
uniform float glow = 0.0;
uniform float rough = 0.5;
uniform vec2 blocks = vec2(0.0);
uniform float depth = 0.6;
uniform sampler2D noise : repeat_enable, filter_linear_mipmap;

varying vec3 place;
varying vec3 way;
varying float upward;
varying float worn;

float uneven(float pitch) {
	vec3 share = pow(abs(way), vec3(4.0));
	share /= max(share.x + share.y + share.z, 0.0001);
	return (texture(noise, place.zy * pitch).r * share.x + texture(noise, place.xz * pitch).r * share.y + texture(noise, place.xy * pitch).r * share.z) * 2.0 - 1.0;
}

void vertex() {
	place = VERTEX * vec3(length(MODEL_MATRIX[0].xyz), length(MODEL_MATRIX[1].xyz), length(MODEL_MATRIX[2].xyz));
	way = NORMAL;
	upward = normalize(MODEL_NORMAL_MATRIX * NORMAL).y;
	worn = UV2.x;
}

void fragment() {
	float light = worn + rough * (0.75 * uneven(0.09) + 0.45 * uneven(0.37)) + 0.16 * max(upward, 0.0) - 0.42 * max(-upward, 0.0);
	light -= 0.3 * pow(1.0 - clamp(dot(normalize(NORMAL), VIEW), 0.0, 1.0), 2.0);

	// Blocks are laid in courses, every other one shifted by half a block, with a groove between them and light on the edge that faces up.
	if (blocks.x > 0.0) {
		float course = blocks.y > 0.0 ? floor(place.y / blocks.y) : 0.0;
		float along = UV.x * blocks.x + 0.5 * mod(course, 2.0);
		float aside = (fract(along) - 0.5) / blocks.x * TAU * length(place.xz);
		float half_wide = 0.5 / blocks.x * TAU * length(place.xz);
		float above = blocks.y > 0.0 ? (fract(place.y / blocks.y) - 0.5) * blocks.y : 0.0;
		float inside = min(half_wide - abs(aside), blocks.y > 0.0 ? blocks.y * 0.5 - abs(above) : 1000.0);
		float size = blocks.y > 0.0 ? min(blocks.y, half_wide * 2.0) : 0.8;
		light += 0.3 * exp(-pow((inside / size - 0.075) / 0.035, 2.0)) - 0.9 * exp(-pow(inside / size / 0.035, 2.0));
		light += 0.3 * (grain(vec2(mod(floor(along), blocks.x) * 7.0 + 3.0, course * 13.0 + 5.0)) - 0.5);
	}

	ALBEDO = painted(albedo.rgb, light);
	EMISSION = ALBEDO * glow;
	ROUGHNESS = 1.0 - gloss * 0.5;
	SPECULAR = 0.0;
}

void light() {
	float facing = dot(NORMAL, LIGHT);

	if (LIGHT_IS_DIRECTIONAL) {
		float lit = smoothstep(-0.55, 0.75, facing) * smoothstep(0.1, 0.9, ATTENUATION);
		float shine = (1.0 - ROUGHNESS) * 1.2;
		DIFFUSE_LIGHT += sunlit(ALBEDO, lit, depth) * LIGHT_COLOR / PI;
		DIFFUSE_LIGHT += shine * pow(max(dot(NORMAL, normalize(VIEW + LIGHT)), 0.0), 20.0) * lit * LIGHT_COLOR / PI;
	} else {
		DIFFUSE_LIGHT += smoothstep(-0.1, 0.35, facing) * ATTENUATION * LIGHT_COLOR / PI;
	}
}
