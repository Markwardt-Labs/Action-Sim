shader_type spatial;
render_mode cull_back, ambient_light_disabled, depth_draw_never;

// A body that is faint: the same as any other, but it can be seen through.
#define FORGOTTEN

#include "res://Shaders/Character.gdshaderinc"
