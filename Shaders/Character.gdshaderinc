#include "res://Shaders/Painted.gdshaderinc"

// A body: it wears a picture that already holds its light and shade, so the light of the world only leans on it.
uniform sampler2D picture : source_color, filter_linear_mipmap_anisotropic, repeat_disable;
uniform sampler2D paint : source_color, filter_linear_mipmap_anisotropic, repeat_disable, hint_default_transparent;
uniform vec4 flare : source_color = vec4(0.0);
uniform float depth = 0.36;
instance uniform vec4 flash : source_color, instance_index(0) = vec4(0.0);
instance uniform float fade : instance_index(1) = 1.0;
instance uniform float faint : instance_index(2) = 0.0;

varying float gloss;
varying float shelter;
varying float form;
varying float glow;

void vertex() {
	gloss = COLOR.r;
	shelter = COLOR.g;
	form = COLOR.b * 2.0 - 1.0;
	glow = COLOR.a;
}

void fragment() {
	if (fade < 0.995 && grain(FRAGCOORD.xy) > fade) {
		discard;
	}

	// Halfway between two corners that face opposite ways there is no direction left, and beyond the edge of a thin face, where the picture is sampled too, what its corners hold leaves its range. Either would shine like a star.
	if (!(dot(NORMAL, NORMAL) > 0.5)) {
		NORMAL = vec3(0.0, 0.0, 1.0);
	}

	vec4 under = texture(picture, UV);
	vec4 over = texture(paint, UV2);
	float takes = under.a * flare.a * (1.0 - over.a);
	float bright = dot(under.rgb, vec3(0.3, 0.55, 0.15));
	vec3 color = mix(mix(under.rgb, over.rgb, over.a), flare.rgb * (0.25 + 0.75 * sqrt(bright)), takes);
	// What is painted stays to be seen through a flash: it bleaches the picture instead of laying light over it.
	color = mix(color, flash.rgb * (0.3 + 0.7 * sqrt(dot(color, vec3(0.3, 0.55, 0.15)))), flash.a);

#ifdef FORGOTTEN
	// Whoever is half forgotten turns as pale as mist. What they are painted with is still there, only thinner, and stays longest along their outline.
	float held = 0.36 + 0.7 * sqrt(dot(color, vec3(0.3, 0.55, 0.15)));
	float rim = pow(1.0 - clamp(dot(normalize(NORMAL), VIEW), 0.0, 1.0), 2.0);
	color = mix(color, vec3(0.7, 0.81, 0.9) * held, min(faint * (0.85 + 0.5 * rim), 0.9));
	ALPHA = mix(1.0, 0.24 + 0.5 * rim, smoothstep(0.0, 1.0, faint)) * (1.0 - smoothstep(0.8, 1.0, faint));
#endif

	ALBEDO = painted(color, form);
	EMISSION = ALBEDO * (clamp(glow, 0.0, 1.0) * 1.4 + flash.a * 0.6) + flare.rgb * smoothstep(0.6, 1.0, takes) * 0.7;
	ROUGHNESS = 1.0 - clamp(gloss, 0.0, 1.0) * 0.5;
	SPECULAR = 0.0;
}

void light() {
	float facing = dot(NORMAL, LIGHT);

	if (LIGHT_IS_DIRECTIONAL) {
		float lit = smoothstep(-0.75, 0.7, facing) * mix(smoothstep(0.1, 0.9, ATTENUATION), 1.0, clamp(shelter, 0.0, 1.0));
		float shine = (1.0 - ROUGHNESS) * 1.2;
		DIFFUSE_LIGHT += sunlit(ALBEDO, lit, depth) * LIGHT_COLOR / PI;
		DIFFUSE_LIGHT += shine * pow(max(dot(NORMAL, normalize(VIEW + LIGHT)), 0.0), 20.0) * lit * LIGHT_COLOR / PI;
	} else {
		DIFFUSE_LIGHT += smoothstep(-0.1, 0.35, facing) * ATTENUATION * LIGHT_COLOR / PI;
	}
}
