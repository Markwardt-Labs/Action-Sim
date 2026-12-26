shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_back, depth_draw_never, shadows_disabled, fog_disabled;

// A figure of light: soft inside, bright where it turns away from the eye, and gone toward its feet.
uniform sampler2D noise : repeat_enable, filter_linear_mipmap;
instance uniform vec4 tint : source_color = vec4(1.0);
instance uniform float strength = 1.0;

varying vec3 place;

void vertex() {
	place = VERTEX;
	VERTEX.x += 0.012 * sin(TIME * 1.1 + VERTEX.y * 4.0) * smoothstep(1.2, 0.0, VERTEX.y);
}

void fragment() {
	float facing = abs(dot(normalize(NORMAL), normalize(VIEW)));
	float rim = pow(1.0 - facing, 1.4);
	float weave = texture(noise, place.xy * vec2(0.45, 0.3) + vec2(place.z * 0.3, -TIME * 0.05)).r;
	float foot = smoothstep(0.02, 0.75, place.y + (weave - 0.5) * 0.7);
	float amount = (0.52 + 0.7 * rim) * (0.6 + 0.8 * weave) * foot * strength * tint.a;
	ALBEDO = mix(tint.rgb, vec3(1.0, 0.98, 0.9), clamp(rim * 1.2 - 0.1, 0.0, 0.75)) * amount;
	ALPHA = clamp(amount * 0.8, 0.0, 1.0);
}
