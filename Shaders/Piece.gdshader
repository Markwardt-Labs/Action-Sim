shader_type spatial;
render_mode cull_back, ambient_light_disabled;

#include "res://Shaders/Painted.gdshaderinc"
#include "res://Shaders/Parted.gdshaderinc"

// A thing of the story, from the train to a loaf of bread: it wears a picture that holds its light and shade. What the picture marks takes on a fresh coat of paint, what glows can be lit and put out, and a gleam runs over a thing that somebody could use.
uniform sampler2D picture : source_color, filter_linear_mipmap_anisotropic, repeat_disable;
uniform sampler2D noise : repeat_enable, filter_linear_mipmap;
uniform vec4 coat : source_color = vec4(0.0);
uniform float plain = 0.55;
uniform float rough = 0.2;
uniform float depth = 0.5;
instance uniform float lamps : instance_index(0) = 1.0;
instance uniform float fade : instance_index(1) = 1.0;
instance uniform float gleam : instance_index(2) = -1000.0;
instance uniform float sway : instance_index(3) = 0.0;
// What lies behind this plane of the world is not through the sky yet.
instance uniform vec4 veil : instance_index(4) = vec4(0.0);

varying float gloss;
varying float shelter;
varying float form;
varying float glow;
varying vec3 place;
varying vec3 way;
varying vec3 world;

void vertex() {
	gloss = COLOR.r;
	shelter = COLOR.g;
	// Bodies are lit from the front, and their sides lie in shade. A thing is seen from all around.
	form = COLOR.b * 2.0 - 1.0 + 0.26 * NORMAL.x * NORMAL.x;
	glow = COLOR.a;
	place = VERTEX;
	way = NORMAL;
	VERTEX.xz += sway * vec2(sin(TIME * 1.7 + VERTEX.y * 0.9), cos(TIME * 1.3 + VERTEX.y * 1.1 + VERTEX.x * 0.4));
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

float uneven(float pitch) {
	vec3 share = pow(abs(way), vec3(4.0));
	share /= max(share.x + share.y + share.z, 0.0001);
	return (texture(noise, place.zy * pitch).r * share.x + texture(noise, place.xz * pitch).r * share.y + texture(noise, place.xy * pitch).r * share.z) * 2.0 - 1.0;
}

void fragment() {
	float through = dot(world, veil.xyz) - veil.w;

	if (through < 0.0 || (fade < 0.995 && grain(FRAGCOORD.xy) > fade) || (!IN_SHADOW_PASS && parted(world, FRAGCOORD.xy, 0.0))) {
		discard;
	}

	if (!(dot(NORMAL, NORMAL) > 0.5)) {
		NORMAL = vec3(0.0, 0.0, 1.0);
	}

	vec4 under = texture(picture, UV);
	vec3 color = under.rgb;

	// How light or dark the old paint is here tells how light or dark the new one is.
	if (coat.a > 0.0) {
		float bright = dot(pow(under.rgb, vec3(1.0 / 2.2)), vec3(0.3, 0.55, 0.15)) / plain - 1.0;
		color = mix(color, painted(coat.rgb, bright < 0.0 ? bright * 1.3 : bright * 1.6), under.a * coat.a);
	}

	color = painted(color, form + rough * (0.7 * uneven(0.11) + 0.5 * uneven(0.43)));
	float shining = clamp(glow, 0.0, 1.0);
	float band = (place.y + place.x * 0.5 - gleam) / 0.09;
	float shine = exp(-band * band);
	// A lamp that is out is dull glass.
	color = mix(color, color * 0.2 + vec3(0.02, 0.034, 0.05), shining * (1.0 - clamp(lamps, 0.0, 1.0)));
	color = mix(color, vec3(1.0, 0.93, 0.76), shine * 0.55);
	ALBEDO = color;
	EMISSION = ALBEDO * (shining * lamps * 1.5 + shine * 0.5) + vec3(0.9, 0.75, 1.0) * dot(veil.xyz, veil.xyz) * exp(-through * 0.8);
	ROUGHNESS = 1.0 - clamp(gloss, 0.0, 1.0) * 0.5;
	SPECULAR = 0.0;
}

void light() {
	float facing = dot(NORMAL, LIGHT);

	if (LIGHT_IS_DIRECTIONAL) {
		float lit = smoothstep(-0.65, 0.72, facing) * mix(smoothstep(0.1, 0.9, ATTENUATION), 1.0, clamp(shelter, 0.0, 1.0) * 0.5);
		float shine = (1.0 - ROUGHNESS) * 1.2;
		DIFFUSE_LIGHT += sunlit(ALBEDO, lit, depth) * LIGHT_COLOR / PI;
		DIFFUSE_LIGHT += shine * pow(max(dot(NORMAL, normalize(VIEW + LIGHT)), 0.0), 24.0) * lit * LIGHT_COLOR / PI;
	} else {
		DIFFUSE_LIGHT += smoothstep(-0.1, 0.35, facing) * ATTENUATION * LIGHT_COLOR / PI;
	}
}
