// What leaves, grass and the pictures of far trees have in common: the colors behind the four channels of what is painted on them, and how the sun falls on them. Expects Painted and Place before it.
uniform float depth = 0.6;
// Whether it grows close on the ground and is lit like that.
uniform float rooted = 0.0;

// How much of the sun reaches a place before any shadow is asked for: all of it, but for a picture, which throws no shadow on itself.
varying float sunny;

// Petals from violet over rose, white and yellow to the red of berries.
vec3 petal(float hue) {
	vec3 color = mix(vec3(0.5, 0.44, 0.82), vec3(0.86, 0.5, 0.66), smoothstep(0.0, 0.25, hue));
	color = mix(color, vec3(0.96, 0.9, 0.92), smoothstep(0.25, 0.5, hue));
	color = mix(color, vec3(0.97, 0.8, 0.32), smoothstep(0.5, 0.75, hue));
	return mix(color, vec3(0.72, 0.16, 0.2), smoothstep(0.75, 1.0, hue));
}

// Light in red, warmth in green, and in blue whether it is a leaf, wood, a seed head or a petal.
vec3 leafy(vec4 leaf, vec3 tint) {
	float warmth = (leaf.g - 0.5) * 2.0;
	vec3 color = tint * vec3(1.0 + 0.13 * warmth, 1.0 + 0.02 * warmth, 1.0 - 0.16 * warmth);
	vec3 other = mix(vec3(0.5, 0.4, 0.33), vec3(0.6, 0.42, 0.26), smoothstep(0.52, 0.64, leaf.b));
	other = mix(other, petal(leaf.g), smoothstep(0.75, 1.0, leaf.b));
	return mix(color, other, smoothstep(0.1, 0.4, leaf.b));
}

// How much of a leaf is there, when it is so small that the picture would thin out.
float covering(sampler2D sprays, float alpha, vec2 at) {
	vec2 size = vec2(textureSize(sprays, 0));
	float wide = max(length(dFdx(at) * size), length(dFdy(at) * size));
	return clamp(alpha * (1.0 + max(log2(wide), 0.0) * 0.28), 0.0, 1.0);
}

void light() {
	float facing = dot(NORMAL, LIGHT);

	if (LIGHT_IS_DIRECTIONAL) {
		float lit = mix(smoothstep(-0.75, 0.75, facing) * mix(0.3, 1.0, smoothstep(0.1, 0.9, ATTENUATION) * sunny), smoothstep(-0.05, 0.62, facing) * smoothstep(0.08, 0.92, ATTENUATION), rooted);
		// The sun shines through the leaves it stands behind.
		float through = pow(max(dot(-LIGHT, VIEW), 0.0), 3.0) * 0.35 * mix(1.0, ATTENUATION * 0.5, rooted);
		DIFFUSE_LIGHT += (sunlit(ALBEDO, lit, depth) + through) * LIGHT_COLOR / PI;
	} else {
		DIFFUSE_LIGHT += smoothstep(-0.5, 0.6, facing) * ATTENUATION * LIGHT_COLOR / PI;
	}
}
