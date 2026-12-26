shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never, shadows_disabled;

// Thistledown and a few leaves in the air around the eye. Each has its place in a box that goes along with the eye and wraps around, so that there are always some and none is ever made or taken away.
uniform vec3 eye = vec3(0.0);
uniform vec3 room = vec3(26.0, 11.0, 26.0);
uniform vec3 breeze = vec3(0.35, 0.02, 0.18);
uniform vec3 down_color : source_color = vec3(1.0, 0.98, 0.92);
uniform vec3 leaf_color : source_color = vec3(0.86, 0.52, 0.2);
uniform float leaves = 1.0;
uniform float glow = 0.0;

varying vec4 data;
varying float fading;

void vertex() {
	data = INSTANCE_CUSTOM;
	bool is_leaf = data.w < 0.16;
	vec3 home = MODEL_MATRIX[3].xyz * room;
	vec3 fall = is_leaf ? vec3(breeze.x * 1.6, -0.55, breeze.z * 1.6) : breeze;
	vec3 at = home + fall * TIME * (0.7 + 0.6 * data.y) + vec3(sin(TIME * 0.8 + data.x * 30.0), sin(TIME * 0.5 + data.y * 30.0) * 0.6, cos(TIME * 0.67 + data.z * 30.0)) * (is_leaf ? 0.5 : 0.8);
	at = eye + mod(at - eye + room * 0.5, room) - room * 0.5;
	vec3 off = abs(at - eye) / (room * 0.5);
	fading = smoothstep(1.0, 0.72, max(off.x, max(off.y, off.z))) * smoothstep(0.7, 2.0, distance(at, eye)) * (is_leaf ? leaves : 1.0);
	float size = is_leaf ? 0.085 : 0.034 + 0.026 * data.z;
	float turn = TIME * (is_leaf ? 2.1 : 0.4) * (data.y - 0.5) * 2.0 + data.x * 6.0;
	vec2 corner = VERTEX.xy * vec2(is_leaf ? 0.2 + 0.8 * abs(sin(TIME * 1.6 + data.z * 9.0)) : 1.0, 1.0);
	corner = vec2(corner.x * cos(turn) - corner.y * sin(turn), corner.x * sin(turn) + corner.y * cos(turn));
	vec4 center = VIEW_MATRIX * vec4(at, 1.0);
	center.xy += corner * size;
	POSITION = PROJECTION_MATRIX * center;
}

void fragment() {
	vec2 at = UV * 2.0 - 1.0;
	float reach = length(at);

	if (data.w < 0.16) {
		float half_wide = 0.52 * sin(clamp(at.x * 0.5 + 0.5, 0.0, 1.0) * PI);
		ALPHA = smoothstep(0.0, 0.08, half_wide - abs(at.y)) * fading;
		ALBEDO = leaf_color * (at.y > 0.0 ? 1.15 : 0.8) * (0.7 + 0.6 * data.x);
	} else {
		float rays = 0.7 + 0.3 * cos(atan(at.y, at.x) * 19.0 + data.x * 9.0);
		float tuft = smoothstep(1.0, 0.0, reach) * mix(rays, 1.0, smoothstep(0.6, 0.1, reach));
		ALPHA = (tuft * 0.42 + smoothstep(0.2, 0.05, reach) * 0.34) * fading;
		ALBEDO = down_color * (1.0 + glow);
	}
}
