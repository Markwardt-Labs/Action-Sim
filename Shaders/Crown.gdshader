shader_type spatial;
render_mode cull_disabled, ambient_light_disabled, world_vertex_coords, alpha_to_coverage;

#include "res://Shaders/Painted.gdshaderinc"
#include "res://Shaders/Place.gdshaderinc"
#include "res://Shaders/Leafy.gdshaderinc"
#include "res://Shaders/Span.gdshaderinc"

// Trees and shrubs far away: a picture of each on a card that turns to the eye about its trunk, lit as if it were round. The custom data of an instance holds which picture it shows and whether that is turned over, and from how far away it is there.
uniform sampler2D sprays : filter_linear_mipmap_anisotropic, repeat_disable;
uniform vec2 extent = vec2(0.125, 0.25);

varying vec3 world;
varying vec2 there;
varying vec2 shape;

void vertex() {
	vec3 origin = MODEL_MATRIX[3].xyz;
	vec2 size = vec2(length(MODEL_MATRIX[0].xyz), length(MODEL_MATRIX[1].xyz));
	vec3 toward = viewer - origin;
	vec3 flat_way = normalize(vec3(toward.x, 0.001, toward.z));
	vec3 right = normalize(cross(vec3(0.0, 1.0, 0.0), flat_way));
	there = vec2(INSTANCE_CUSTOM.w > 0.0 ? smoothstep(INSTANCE_CUSTOM.w - span.z, INSTANCE_CUSTOM.w, length(toward)) : 1.0, 1.0);
	shape = vec2(UV.x * 2.0 - 1.0, 1.0 - UV.y);
	// Seen from above, a crown leans back a little, or it would look like a board.
	vec3 up = normalize(vec3(0.0, 1.0, 0.0) - flat_way * 0.45 * clamp(toward.y / max(length(toward.xz), 1.0), 0.0, 1.0));
	world = origin + right * shape.x * size.x + up * shape.y * 2.0 * size.y;
	world = blown(world, 0.12 * shape.y, INSTANCE_CUSTOM.x * 7.0);
	NORMAL = normalize(right * shape.x * 0.95 + vec3(0.0, shape.y * 1.5 - 0.35, 0.0) + flat_way * 0.8);
	// The lower half of a crown lies in the shade of the upper one, and so does the side away from the sun.
	vec3 sunward = normalize(vec3(mist_sun.x, 0.001, mist_sun.z));
	sunny = clamp(shape.y * 0.7 - 0.12 + 0.3 * dot(right * shape.x + flat_way * 0.7, sunward), 0.0, 1.0);
	UV = INSTANCE_CUSTOM.xy + vec2(mix(UV.x, 1.0 - UV.x, INSTANCE_CUSTOM.z), UV.y) * extent;
	VERTEX = there.x * there.y > 0.0 ? folded(world) : vec3(0.0);
}

void fragment() {
	if (absent(there, FRAGCOORD.xy)) {
		discard;
	}

	vec4 leaf = texture(sprays, UV);
	ALPHA = covering(sprays, leaf.a, UV);
	ALPHA_SCISSOR_THRESHOLD = 0.42;
	ALPHA_ANTIALIASING_EDGE = 0.3;
	ALPHA_TEXTURE_COORDINATE = UV * vec2(textureSize(sprays, 0));
	float broad = texture(noise, world.xz * 0.07 + world.y * 0.05).r * 2.0 - 1.0;
	float light = (COLOR.a - 0.5) * 2.0 + (leaf.r - 0.5) * 1.7 + 0.2 * broad - 0.18;
	ALBEDO = drained(painted(linear(leafy(leaf, COLOR.rgb)), light));
	NORMAL = FRONT_FACING ? NORMAL : -NORMAL;
	ROUGHNESS = 1.0;
	SPECULAR = 0.0;
	FOG = left(world, CAMERA_POSITION_WORLD, mist(world, CAMERA_POSITION_WORLD));

	if (FOG.a < 0.0) {
		discard;
	}
}
