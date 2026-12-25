shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// A flat disc on which a ring, a spiral or a filled circle is drawn: shock waves, marks on the ground and whirlpools. A ring is brightest close to its rim and fades inward, like a wave that spreads.
instance uniform vec4 tint : source_color = vec4(1.0);
instance uniform float strength = 1.0;
instance uniform float inner = 0.7;
instance uniform float arms = 0.0;
instance uniform float spin = 0.0;

void fragment() {
	vec2 from = UV * 2.0 - 1.0;
	float reach = length(from);
	float turn = atan(from.y, from.x);
	float across = clamp((reach - inner) / (1.0 - inner), 0.0, 1.0);
	float band = pow(across, 1.3) * smoothstep(1.0, 0.8, across) * 1.4;
	float soft = smoothstep(1.0, inner, reach) * 0.08 * step(reach, 1.0);
	float swirl = arms > 0.0 ? 0.5 + 0.5 * sin(turn * arms + reach * 9.0 - spin) : 1.0;
	float amount = (band + soft) * swirl * strength * tint.a;
	ALBEDO = tint.rgb * amount;
	ALPHA = clamp(amount * 0.6, 0.0, 1.0);
}
