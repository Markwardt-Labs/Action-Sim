shader_type spatial;
render_mode unshaded, cull_front, shadows_disabled;

// The dark line around a body: its back faces, pushed outward by a steady width on the screen.
uniform vec4 color : source_color = vec4(0.07, 0.05, 0.13, 1.0);
uniform float width = 2.2;
instance uniform float fade : instance_index(1) = 1.0;

float grain(vec2 at) {
	return fract(52.9829189 * fract(dot(at, vec2(0.06711056, 0.00583715))));
}

void vertex() {
	vec4 clip = PROJECTION_MATRIX * (MODELVIEW_MATRIX * vec4(VERTEX, 1.0));
	vec3 normal = normalize(MODELVIEW_NORMAL_MATRIX * NORMAL);
	vec2 away = (PROJECTION_MATRIX * vec4(normal, 0.0)).xy;
	float reach = width * clamp(7.0 / max(clip.w, 0.01), 0.3, 1.25);
	clip.xy += normalize(away + vec2(0.00001)) / VIEWPORT_SIZE * 2.0 * reach * clip.w;
	POSITION = clip;
}

void fragment() {
	if (fade < 0.995 && grain(FRAGCOORD.xy) > fade) {
		discard;
	}

	ALBEDO = color.rgb;
}
