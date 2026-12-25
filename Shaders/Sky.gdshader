shader_type sky;

// Dusk above a sea of clouds: a banded gradient, a low sun with a wide glow, stars toward the top and slow painted clouds.
uniform vec3 top_color : source_color = vec3(0.1, 0.12, 0.38);
uniform vec3 middle_color : source_color = vec3(0.62, 0.36, 0.72);
uniform vec3 horizon_color : source_color = vec3(1.0, 0.68, 0.45);
uniform vec3 depth_color : source_color = vec3(0.32, 0.36, 0.72);
uniform vec3 sun_color : source_color = vec3(1.0, 0.86, 0.6);
uniform vec3 sun_direction = vec3(0.3, 0.25, -0.9);
uniform sampler2D noise : repeat_enable, filter_linear_mipmap;

float hash(vec3 cell) {
	cell = fract(cell * 0.3183099 + vec3(0.71, 0.113, 0.419));
	cell *= 17.0;
	return fract(cell.x * cell.y * cell.z * (cell.x + cell.y + cell.z));
}

void sky() {
	vec3 look = normalize(EYEDIR);
	float height = look.y;
	vec3 color = mix(horizon_color, middle_color, smoothstep(-0.02, 0.28, height));
	color = mix(color, top_color, smoothstep(0.2, 0.85, height));
	color = mix(color, depth_color, smoothstep(0.0, -0.45, height));

	vec3 sun = normalize(sun_direction);
	float toward = max(dot(look, sun), 0.0);
	color += sun_color * (smoothstep(0.9968, 0.9976, toward) * 0.9 + pow(toward, 9.0) * 0.32 + pow(toward, 90.0) * 0.3);

	vec3 grid = look * 70.0;
	vec3 cell = floor(grid);
	float seed = hash(cell);
	float spark = smoothstep(0.22, 0.0, length(fract(grid) - 0.5)) * step(0.975, seed);
	float twinkle = 0.6 + 0.4 * sin(TIME * (1.0 + seed * 3.0) + seed * 40.0);
	color += vec3(0.9, 0.95, 1.0) * spark * twinkle * smoothstep(0.15, 0.6, height) * 1.6;

	vec2 plane = look.xz / (abs(height) + 0.35);
	float drift = TIME * 0.004;
	float puff = texture(noise, plane * 0.11 + vec2(drift, drift * 0.4)).r * 0.65 + texture(noise, plane * 0.27 - vec2(drift * 1.7, 0.0)).r * 0.35;
	float band = smoothstep(0.55, 0.05, abs(height - 0.06)) * 0.75 + smoothstep(0.1, -0.5, height);
	float cloud = smoothstep(0.5, 0.74, puff) * clamp(band, 0.0, 1.0);
	vec3 cloud_color = mix(vec3(0.5, 0.42, 0.74), vec3(1.0, 0.84, 0.74), smoothstep(-0.3, 0.3, height) * (0.45 + 0.55 * pow(toward, 2.0)));
	color = mix(color, cloud_color, cloud * 0.85);

	COLOR = color;
}
