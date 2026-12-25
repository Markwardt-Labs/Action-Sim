shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled;

// A column of light with a jagged core, for bolts from the sky and pillars of light.
instance uniform vec4 tint : source_color = vec4(1.0);
instance uniform float strength = 1.0;
instance uniform float jag = 0.0;
uniform sampler2D noise : repeat_enable, filter_linear_mipmap;

void fragment() {
	float side = abs(dot(normalize(NORMAL), normalize(VIEW)));
	float wander = jag > 0.0 ? texture(noise, vec2(UV.x * 2.0, UV.y * 1.5 - TIME * 3.0)).r : 0.5;
	float core = smoothstep(0.35, 1.0, side + (wander - 0.5) * jag);
	float ends = smoothstep(0.0, 0.12, UV.y) * smoothstep(1.0, 0.75, UV.y);
	ALBEDO = mix(tint.rgb, vec3(1.0), core * 0.45) * (core * 0.85 + 0.1) * ends * strength * tint.a;
}
