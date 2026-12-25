shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// A column of light: a shaft one sees through, or a jagged bolt with a white core. It covers a part of what is behind it, or it would lose its color before a bright sky.
instance uniform vec4 tint : source_color = vec4(1.0);
instance uniform float strength = 1.0;
instance uniform float jag = 0.0;
uniform sampler2D noise : repeat_enable, filter_linear_mipmap;

void fragment() {
	float side = abs(dot(normalize(NORMAL), normalize(VIEW)));
	float wander = jag > 0.0 ? texture(noise, vec2(UV.x * 2.0, UV.y * 1.5 - TIME * 3.0)).r : 0.5;
	float core = smoothstep(0.35, 1.0, side + (wander - 0.5) * jag);
	float ends = smoothstep(0.0, 0.12, UV.y) * smoothstep(1.0, 0.75, UV.y);
	float amount = (core * 0.85 + 0.1) * ends * strength * tint.a * (jag > 0.0 ? 1.0 : 0.38);
	ALBEDO = mix(tint.rgb, vec3(1.0), core * 0.45) * amount;
	ALPHA = clamp(amount * 0.6, 0.0, 1.0);
}
