shader_type spatial;
render_mode cull_back, ambient_light_disabled;

// The paving of the plaza, drawn from rings and spokes around its middle rather than from a picture.
uniform float radius = 19.0;
uniform vec4 stone_a : source_color = vec4(0.86, 0.8, 0.7, 1.0);
uniform vec4 stone_b : source_color = vec4(0.74, 0.72, 0.78, 1.0);
uniform vec4 stone_c : source_color = vec4(0.62, 0.68, 0.8, 1.0);
uniform vec4 inlay : source_color = vec4(0.95, 0.72, 0.32, 1.0);
uniform vec4 line : source_color = vec4(0.22, 0.2, 0.34, 1.0);
uniform vec4 shade : source_color = vec4(0.5, 0.48, 0.74, 1.0);
uniform vec4 glow : source_color = vec4(0.3, 0.95, 0.9, 1.0);
uniform float pulse = 0.0;

varying vec3 place;

float hash(vec2 cell) {
	return fract(sin(dot(cell, vec2(127.1, 311.7))) * 43758.5453);
}

void vertex() {
	place = VERTEX;
}

void fragment() {
	vec2 ground = place.xz;
	float reach = length(ground);
	float turn = atan(ground.y, ground.x);
	float bands = 8.0;
	float width = radius / bands;
	float ring = floor(reach / width);
	float count = 6.0 * (ring + 1.0);
	float slice = (turn / TAU + 0.5 + ring * 0.37) * count;
	float tile = hash(vec2(ring, floor(slice)));
	vec3 color = tile < 0.4 ? stone_a.rgb : tile < 0.75 ? stone_b.rgb : stone_c.rgb;
	color *= 0.94 + 0.1 * hash(vec2(floor(slice) + 3.0, ring + 9.0));

	float joint = min(fract(reach / width), 1.0 - fract(reach / width)) * width;
	float seam = min(fract(slice), 1.0 - fract(slice)) / count * TAU * max(reach, 0.2);
	float grout = 1.0 - smoothstep(0.02, 0.05, min(joint, seam));
	color = mix(color, line.rgb, grout * 0.7);

	// An eight pointed star in the middle, long points to the four winds and short ones between.
	float points = abs(fract(turn / TAU * 4.0 + 0.5) - 0.5) * 2.0;
	float between = abs(fract(turn / TAU * 4.0) - 0.5) * 2.0;
	float star = max(smoothstep(0.0, 0.06, (1.0 - points) * 4.3 - reach), smoothstep(0.0, 0.06, (1.0 - between) * 2.5 - reach));
	float disc = smoothstep(4.95, 4.9, reach);
	color = mix(color, mix(stone_c.rgb * 0.8, stone_a.rgb, 0.25), disc);
	color = mix(color, inlay.rgb, star * disc);
	color = mix(color, line.rgb, smoothstep(0.07, 0.03, abs(reach - 4.95)) * 0.8);

	float trim = smoothstep(radius - 1.1, radius - 1.0, reach);
	color = mix(color, inlay.rgb * (0.85 + 0.15 * step(0.5, fract(turn / TAU * 48.0))), trim);
	color = mix(color, line.rgb, smoothstep(0.06, 0.02, abs(reach - (radius - 1.05))) * 0.8);

	float channel = smoothstep(0.09, 0.05, abs(reach - width * 3.0)) + smoothstep(0.09, 0.05, abs(reach - width * 6.0));
	float shimmer = 0.55 + 0.45 * sin(TIME * 1.4 - reach * 0.9 + turn * 2.0);
	ALBEDO = mix(color, glow.rgb * 0.35, clamp(channel, 0.0, 1.0));
	EMISSION = glow.rgb * clamp(channel, 0.0, 1.0) * (0.7 + shimmer * 0.8 + pulse * 2.0);
	ROUGHNESS = 1.0;
	SPECULAR = 0.0;
}

void light() {
	if (LIGHT_IS_DIRECTIONAL) {
		float lit = smoothstep(0.0, 0.07, dot(NORMAL, LIGHT)) * smoothstep(0.25, 0.75, ATTENUATION);
		DIFFUSE_LIGHT += mix(shade.rgb, vec3(1.0), lit) * LIGHT_COLOR / PI;
	} else {
		DIFFUSE_LIGHT += smoothstep(-0.1, 0.35, dot(NORMAL, LIGHT)) * ATTENUATION * LIGHT_COLOR / PI;
	}
}
