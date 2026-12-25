shader_type spatial;
render_mode cull_back, ambient_light_disabled;

// Flat colors in two bands: every surface is either in the light or in a tinted shade, with a bright edge against the light.
uniform vec4 albedo : source_color = vec4(1.0);
uniform vec4 shade : source_color = vec4(0.52, 0.5, 0.72, 1.0);
uniform vec4 glow : source_color = vec4(0.0, 0.0, 0.0, 1.0);
uniform float glow_energy = 0.0;
uniform float rim = 0.3;
uniform float gloss = 0.0;
uniform float lower = 0.0;
instance uniform vec4 flash : source_color, instance_index(0) = vec4(0.0);
instance uniform float fade : instance_index(1) = 1.0;

varying float height;

float grain(vec2 at) {
	return fract(52.9829189 * fract(dot(at, vec2(0.06711056, 0.00583715))));
}

void vertex() {
	height = VERTEX.y;
}

void fragment() {
	if (fade < 0.995 && grain(FRAGCOORD.xy) > fade) {
		discard;
	}

	ALBEDO = albedo.rgb * (1.0 - lower * smoothstep(0.1, -0.25, height));
	EMISSION = glow.rgb * glow_energy + flash.rgb * flash.a;
	ROUGHNESS = 1.0;
	SPECULAR = 0.0;
}

void light() {
	float facing = dot(NORMAL, LIGHT);

	if (LIGHT_IS_DIRECTIONAL) {
		float lit = smoothstep(0.0, 0.07, facing) * smoothstep(0.3, 0.6, ATTENUATION);
		float edge = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 3.0);
		vec3 halfway = normalize(VIEW + LIGHT);
		DIFFUSE_LIGHT += mix(shade.rgb, vec3(1.0), lit) * LIGHT_COLOR / PI;
		DIFFUSE_LIGHT += rim * smoothstep(0.5, 0.62, edge) * (0.35 + lit * 0.65) * LIGHT_COLOR / PI;
		DIFFUSE_LIGHT += gloss * smoothstep(0.93, 0.955, dot(NORMAL, halfway)) * lit * LIGHT_COLOR / PI;
	} else {
		DIFFUSE_LIGHT += smoothstep(-0.1, 0.35, facing) * ATTENUATION * LIGHT_COLOR / PI;
	}
}
