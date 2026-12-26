shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// Light that lies on the ground: brightest in the middle and gone without an edge, with a little unrest in it.
instance uniform vec4 tint : source_color = vec4(1.0);
instance uniform float strength = 1.0;
uniform sampler2D noise : repeat_enable, filter_linear_mipmap;

void fragment() {
	float reach = length(UV * 2.0 - 1.0);
	float weave = 0.75 + 0.5 * texture(noise, UV * 0.8 + vec2(TIME * 0.02, -TIME * 0.013)).r;
	float amount = pow(smoothstep(1.0, 0.0, reach), 1.6) * weave * strength * tint.a;
	ALBEDO = tint.rgb * amount;
	ALPHA = clamp(amount * 0.62, 0.0, 1.0);
}
