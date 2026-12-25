shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled;

// Bright sprites that always face the camera. The color of the instance tints it; its custom data holds the turn, the shape and the stretch.
varying float kind;

void vertex() {
	kind = INSTANCE_CUSTOM.y;
	float turn = INSTANCE_CUSTOM.x;
	vec2 corner = VERTEX.xy * vec2(1.0 + INSTANCE_CUSTOM.z, 1.0);
	corner = vec2(corner.x * cos(turn) - corner.y * sin(turn), corner.x * sin(turn) + corner.y * cos(turn));
	float size = length(MODEL_MATRIX[0].xyz);
	vec4 center = VIEW_MATRIX * vec4(MODEL_MATRIX[3].xyz, 1.0);
	POSITION = PROJECTION_MATRIX * (center + vec4(corner * size, 0.0, 0.0));
}

void fragment() {
	vec2 from = UV * 2.0 - 1.0;
	float reach = length(from);
	float shape = kind;
	float soft = smoothstep(1.0, 0.0, reach);
	float core = soft * soft;
	float rays = max(smoothstep(0.16, 0.0, abs(from.x)) * smoothstep(1.0, 0.1, abs(from.y)), smoothstep(0.16, 0.0, abs(from.y)) * smoothstep(1.0, 0.1, abs(from.x)));
	float ring = smoothstep(0.2, 0.0, abs(reach - 0.78));
	float amount = shape < 0.5 ? core : shape < 1.5 ? max(core * 0.6, rays) : shape < 2.5 ? ring : soft;
	ALBEDO = COLOR.rgb * amount * COLOR.a;
}
