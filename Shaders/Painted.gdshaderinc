// What every painted surface has in common: shade deepens a color instead of graying it, by the same rule the pictures of the bodies are painted with, and the light of the world only leans on what is painted.

float grain(vec2 at) {
	return fract(52.9829189 * fract(dot(at, vec2(0.06711056, 0.00583715))));
}

vec3 shaded(vec3 color, float shade) {
	return pow(max(color, vec3(0.0005)), vec3(1.0 + 1.2 * shade)) * pow(1.0 - 0.25 * shade, 2.2);
}

vec3 painted(vec3 color, float light) {
	return light < 0.0 ? shaded(color, min(-light, 1.0)) : pow(max(color, vec3(0.0005)), vec3(1.0 / (1.0 + 0.9 * min(light, 1.0))));
}

// How much sunlight a surface gives back, when it lies in full shade at a depth of one.
vec3 sunlit(vec3 color, float lit, float depth) {
	return shaded(color, (1.0 - lit) * depth) / max(color, vec3(0.0005));
}
