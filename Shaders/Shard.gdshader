shader_type spatial;
render_mode unshaded, cull_disabled, shadows_disabled, fog_disabled;

// A piece of the sky that has fallen out of it. It still has the evening on it, which slides over it as it tumbles, its edges shine, and now and then a whole piece catches the light.
uniform vec3 high_color : source_color = vec3(0.2, 0.19, 0.46);
uniform vec3 middle_color : source_color = vec3(0.47, 0.34, 0.63);
uniform vec3 low_color : source_color = vec3(0.88, 0.53, 0.62);
uniform vec3 back_color : source_color = vec3(0.12, 0.08, 0.24);
uniform vec3 shine = vec3(-0.7, 0.45, 0.5);

varying vec3 facing;
varying vec3 world;
varying vec4 data;
varying float across;

float roll(float seed) {
	return fract(sin(seed * 127.1) * 43758.5453);
}

void vertex() {
	data = INSTANCE_CUSTOM;
	// Every corner sits elsewhere, so no two pieces have the same outline.
	float corner = UV.x + data.x * 91.0;
	VERTEX.xy *= 0.42 + 0.75 * roll(corner);
	VERTEX.xy += vec2(-VERTEX.y, VERTEX.x) * (roll(corner + 0.37) - 0.5) * 0.5;
	VERTEX.x *= 0.65 + 0.5 * data.y;
	across = VERTEX.y;
	facing = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	world = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
	vec3 look = normalize(world - CAMERA_POSITION_WORLD);
	vec3 way = facing * -sign(dot(facing, look) + 0.0001);
	vec3 mirror = reflect(look, way);
	// Where on the sky it came from, and what it mirrors now, across the piece from one edge to the other.
	float height = mirror.y * 0.45 + 0.5 + (data.z - 0.5) * 0.7 + across * 0.22;
	vec3 color = mix(low_color, middle_color, smoothstep(0.0, 0.42, height));
	color = mix(color, high_color, smoothstep(0.42, 1.0, height));
	color *= 0.82 + 0.3 * data.y;
	color = mix(color, back_color, (FRONT_FACING ? 0.0 : 0.55) * step(0.4, data.w));
	float glint = pow(max(dot(mirror, normalize(shine)), 0.0), 26.0);
	float rim = smoothstep(0.925, 0.985, UV.y);
	color = mix(color, vec3(1.0, 0.95, 1.0), clamp(rim * 0.8 + glint, 0.0, 1.0));
	ALBEDO = color * (1.0 + glint * 0.9);
}
