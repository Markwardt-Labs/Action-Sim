// The colors of a meadow, which the ground and the grass on it share, so that the one goes over into the other. Expects Place before it. The picture of the blades decides where one color ends and the next begins, as a brush would.
vec3 meadow(vec2 at, float dry, float blades) {
	float broad = texture(noise, at * 0.021).r * 2.0 - 1.0;
	float middle = texture(noise, at * 0.083 + 0.4).r * 2.0 - 1.0;
	float small = texture(noise, at * 0.31 + 0.7).r * 2.0 - 1.0;
	float brush = (blades - 0.5) * 1.1 + small * 0.35;
	float tone = broad * 1.1 + middle * 0.55 + dry * 1.2 - 0.42;
	vec3 color = mix(vec3(0.38, 0.5, 0.26), vec3(0.45, 0.55, 0.27), smoothstep(-0.5, -0.24, tone + brush * 0.34));
	color = mix(color, vec3(0.53, 0.58, 0.28), smoothstep(-0.12, 0.16, tone + brush * 0.4));
	return mix(color, vec3(0.64, 0.61, 0.31), smoothstep(0.34, 0.62, tone + brush * 0.42));
}
