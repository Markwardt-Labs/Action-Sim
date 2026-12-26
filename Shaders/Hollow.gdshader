shader_type spatial;
render_mode unshaded, cull_back, depth_draw_always, shadows_disabled;

// Leaves nothing but its depth, so that of a body one can see through only the near side is drawn after it.

void vertex() {
	VERTEX -= NORMAL * 0.0008;
}

void fragment() {
	ALBEDO = vec3(0.0);
	ALPHA = 0.0;
}
