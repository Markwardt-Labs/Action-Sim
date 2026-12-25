shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled;

// The streak a blade leaves: bright along its leading edge and fading toward the hilt and toward its tail.
uniform vec4 tint : source_color = vec4(1.0);

void fragment() {
	float across = smoothstep(0.0, 0.85, UV.y);
	float along = COLOR.a;
	ALBEDO = mix(tint.rgb, vec3(1.0), across * across * 0.7) * (0.15 + across * 1.1) * along * tint.a;
}
