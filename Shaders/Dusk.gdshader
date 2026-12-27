shader_type canvas_item;

// The world behind the pages of the hero: out of focus and sunk into dusk, with rings that spread as rain leaves them on water.
uniform sampler2D screen : hint_screen_texture, repeat_disable, filter_linear_mipmap;
uniform float strength = 1.0;
uniform vec2 extent = vec2(1600.0, 900.0);
uniform vec3 high : source_color = vec3(0.13, 0.11, 0.33);
uniform vec3 low : source_color = vec3(0.045, 0.035, 0.13);
uniform vec3 gold : source_color = vec3(1.0, 0.8, 0.42);

float chance(vec2 seed) {
	return fract(sin(dot(seed, vec2(12.9898, 78.233))) * 43758.5453);
}

vec3 blurred(vec2 at, float amount) {
	vec2 off = amount * 7.0 / extent;
	float level = amount * 3.6;
	vec3 sum = textureLod(screen, at, level).rgb * 2.0;
	sum += textureLod(screen, at + off * vec2(1.0, 0.4), level).rgb;
	sum += textureLod(screen, at + off * vec2(-0.4, 1.0), level).rgb;
	sum += textureLod(screen, at + off * vec2(-1.0, -0.4), level).rgb;
	sum += textureLod(screen, at + off * vec2(0.4, -1.0), level).rgb;
	return sum / 6.0;
}

float rings(vec2 place) {
	float light = 0.0;
	for (int drop = 0; drop < 7; drop++) {
		float number = float(drop);
		float age = TIME * 0.11 + number * 0.37;
		float turn = floor(age);
		float life = fract(age);
		vec2 middle = vec2(chance(vec2(number, turn)), chance(vec2(turn, number + 4.0))) * extent;
		float far = length((place - middle) * vec2(1.0, 1.7));
		float wave = life * 460.0;
		float fade = (1.0 - life) * (1.0 - life) * smoothstep(0.0, 0.08, life);
		light += fade * (smoothstep(3.5, 0.0, abs(far - wave)) + 0.5 * smoothstep(2.5, 0.0, abs(far - wave * 0.72)));
	}
	return light;
}

void fragment() {
	vec2 place = UV * extent;
	vec3 world = blurred(SCREEN_UV, strength);
	vec3 dusk = mix(high, low, smoothstep(0.0, 1.0, UV.y));
	float bright = dot(world, vec3(0.3, 0.59, 0.11));
	vec3 sunk = mix(world, vec3(bright), 0.35) * vec3(0.62, 0.58, 0.88);
	vec3 mixed = mix(sunk, dusk, 0.56);
	float edge = length((UV - 0.5) * vec2(1.1, 1.25));
	mixed *= 1.0 - 0.5 * smoothstep(0.3, 0.85, edge);
	mixed += gold * rings(place) * 0.12;
	COLOR = vec4(mix(world, mixed, strength), 1.0);
}
