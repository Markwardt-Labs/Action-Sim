shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// The low wall of light around a court on which a bout is fought. It is brightest where it stands on the floor and breathes slowly on its way up.
instance uniform vec4 tint : source_color = vec4(1.0);
instance uniform float strength = 1.0;
uniform sampler2D noise : repeat_enable, filter_linear_mipmap;

void fragment() {
	float up = clamp(UV.y, 0.0, 1.0);
	float drift = texture(noise, vec2(UV.x * 6.0, up * 0.35 - TIME * 0.05)).r;
	float veil = pow(1.0 - up, 1.7) * (0.35 + 0.65 * drift);
	float foot = smoothstep(0.09, 0.0, up);
	float amount = (veil * 0.42 + foot * 0.7) * strength * tint.a;
	ALBEDO = mix(tint.rgb, vec3(1.0), foot * 0.35) * amount;
	ALPHA = clamp(amount * 0.55, 0.0, 1.0);
}
