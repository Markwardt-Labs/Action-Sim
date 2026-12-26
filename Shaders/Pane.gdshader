shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// The shine on a pane one looks through: two slanting streaks, a breath of mist in the corners and otherwise nothing.
uniform vec4 tint : source_color = vec4(0.86, 0.93, 1.0, 1.0);
uniform sampler2D noise : repeat_enable, filter_linear_mipmap;

void fragment() {
	float slant = UV.x * 1.5 + UV.y * 0.8;
	float streak = smoothstep(0.62, 0.66, slant) * smoothstep(0.9, 0.86, slant) * 0.7 + smoothstep(0.95, 0.98, slant) * smoothstep(1.05, 1.02, slant);
	float worn = texture(noise, UV * vec2(0.7, 0.5)).r;
	vec2 from = abs(UV * 2.0 - 1.0);
	float corner = smoothstep(0.95, 1.7, length(pow(from, vec2(2.0))) + 0.5 * worn);
	float amount = streak * 0.17 * (0.4 + worn) * (1.0 - UV.y * 0.6) + corner * 0.26;
	ALBEDO = tint.rgb * amount;
	ALPHA = clamp(amount * 0.8, 0.0, 1.0);
}
