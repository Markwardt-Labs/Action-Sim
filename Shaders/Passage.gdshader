shader_type spatial;
render_mode unshaded, blend_premul_alpha, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// A passage of mist. In its middle one sees the place it leads to, faint and never still, and toward its rim the mist closes over it. The picture belongs to the upright panel it is drawn on, which stands on the origin.
uniform sampler2D picture : source_color, filter_linear_mipmap, repeat_disable;
uniform sampler2D noise : repeat_enable, filter_linear_mipmap;
uniform vec2 size = vec2(1.45, 3.3);
instance uniform vec4 tint : source_color = vec4(1.0);
instance uniform float strength = 1.0;
instance uniform float open = 1.0;

varying vec3 place;

void vertex() {
	place = VERTEX;
}

void fragment() {
	float wide = texture(noise, place.xy * vec2(0.17, 0.12) + vec2(TIME * 0.012, -TIME * 0.028)).r;
	float fine = texture(noise, place.xy * vec2(0.36, 0.29) + vec2(-TIME * 0.02, -TIME * 0.05)).r;
	float swirl = wide * 0.6 + fine * 0.4;
	vec2 at = vec2(place.x / size.x, place.y / size.y);
	float bend = max(at.y - 0.52, 0.0) / 0.48;
	float away = length(vec2(at.x, bend));
	float body = smoothstep(1.02, 0.5, away + (swirl - 0.5) * 1.1);
	float clear = smoothstep(0.84, 0.26, away + (swirl - 0.5) * 1.0) * open;
	vec3 seen = texture(picture, UV + (vec2(wide, fine) - 0.5) * 0.012).rgb;
	vec3 mist = tint.rgb * (0.62 + 0.62 * swirl);
	vec3 color = mix(mist, seen * (0.9 + 0.3 * swirl), clear * 0.8);
	// Right where the mist parts it is brightest.
	color += tint.rgb * 0.2 * exp(-pow((away - 0.7 + (swirl - 0.5) * 0.9) / 0.17, 2.0)) * open;
	body *= smoothstep(1.0, 0.8, abs(at.x)) * smoothstep(1.0, 0.9, at.y);
	float amount = clamp(body * smoothstep(-0.01, 0.06, at.y + (fine - 0.5) * 0.05) * strength * tint.a, 0.0, 1.0);
	ALBEDO = color * amount;
	ALPHA = amount * 0.94;
}
