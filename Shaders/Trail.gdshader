shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// The streak a blade leaves: brightest a little inside of its rim and fading toward the hilt and toward its tail.
uniform vec4 tint : source_color = vec4(1.0);

void fragment() {
	float across = smoothstep(0.0, 0.9, UV.y);
	float rim = smoothstep(1.0, 0.94, UV.y);
	float along = COLOR.a;
	float amount = (0.06 + across * across * 0.9) * rim * along * tint.a;
	ALBEDO = mix(tint.rgb, vec3(1.0), across * across * 0.6) * amount;
	ALPHA = clamp(amount * 0.5, 0.0, 1.0);
}
