shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled;

// A shell of light that is brightest where it turns away from the eye: domes, bursts and glows.
instance uniform vec4 tint : source_color = vec4(1.0);
instance uniform float strength = 1.0;
instance uniform float edge = 2.0;
instance uniform float fill = 0.1;
uniform sampler2D noise : repeat_enable, filter_linear_mipmap;
uniform float flow = 0.0;

void fragment() {
	float side = 1.0 - abs(dot(normalize(NORMAL), normalize(VIEW)));
	float amount = fill + pow(side, edge);
	float weave = flow > 0.0 ? 0.6 + 0.8 * texture(noise, UV * vec2(3.0, 2.0) + vec2(TIME * flow, -TIME * flow * 0.6)).r : 1.0;
	ALBEDO = tint.rgb * amount * weave * strength * tint.a;
}
