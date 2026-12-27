shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// The light that wheels leave behind on nothing: a band in the color of its corners with a bright thread in it, through which sparks run. Its strength is in the alpha of the corners.
uniform sampler2D noise : repeat_enable, filter_linear_mipmap;

void vertex() {
	COLOR.rgb = pow(COLOR.rgb, vec3(2.2));
}

void fragment() {
	float across = abs(UV.y * 2.0 - 1.0);
	float torn = texture(noise, vec2(UV.x * 0.42, UV.y * 0.16)).r;
	float body = pow(1.0 - across, 1.6) * smoothstep(0.24, 0.62, torn + 0.2 * (1.0 - across));
	float thread = smoothstep(0.34, 0.0, abs(UV.y - 0.5 + (torn - 0.5) * 0.6) * 4.0);
	float run = 0.72 + 0.28 * sin(UV.x * 9.0 + TIME * 21.0);
	float amount = clamp(body * 0.85 + thread * 0.6 * run, 0.0, 1.4) * COLOR.a;
	ALBEDO = mix(COLOR.rgb * 1.3, vec3(1.0), thread * run * 0.45) * amount;
	ALPHA = clamp(amount * 0.8, 0.0, 1.0);
}
