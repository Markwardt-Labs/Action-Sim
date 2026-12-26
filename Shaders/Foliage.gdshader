shader_type spatial;
render_mode cull_disabled, ambient_light_disabled, world_vertex_coords, alpha_to_coverage;

#include "res://Shaders/Painted.gdshaderinc"
#include "res://Shaders/Place.gdshaderinc"

// Leaves, grass and reeds: cards cut out along what is painted on them. All cards of a crown face away from its middle, so that it is lit as one.
uniform sampler2D sprays : filter_linear_mipmap_anisotropic, repeat_disable;
uniform float depth = 0.6;
// How far from the eye cards are left out, or zero to show all of them.
uniform float reach = 0.0;

varying vec3 world;
varying float shown;

void vertex() {
	world = blown(VERTEX, UV2.y, UV2.x);
	shown = 1.0;
	UV += INSTANCE_CUSTOM.xy;

	if (reach > 0.0) {
		// Grass sinks into the ground before it is gone, so that nobody sees it come.
		float away = distance(MODEL_MATRIX[3].xyz, CAMERA_POSITION_WORLD);
		shown = smoothstep(reach, reach * 0.72, away);
		world = mix(MODEL_MATRIX[3].xyz + (world - MODEL_MATRIX[3].xyz) * vec3(1.0, 0.05, 1.0), world, shown);
	}

	VERTEX = folded(world);
}

void fragment() {
	vec4 leaf = texture(sprays, UV);
	float wide = max(length(dFdx(UV)), length(dFdy(UV))) * 1024.0;
	// A leaf right in front of the eye would hide everything.
	ALPHA = clamp(leaf.a * (1.0 + max(log2(wide), 0.0) * 0.28), 0.0, 1.0) * smoothstep(0.3, 0.9, -VERTEX.z);

	// The crowns of trees open wide, and the grass at one's feet stays.
	if (!IN_SHADOW_PASS && parted(world, FRAGCOORD.xy, 1.8 * smoothstep(-0.6, 0.4, world.y - eye_goal.y))) {
		discard;
	}

	ALPHA_SCISSOR_THRESHOLD = 0.42;
	ALPHA_ANTIALIASING_EDGE = 0.3;
	ALPHA_TEXTURE_COORDINATE = UV * 1024.0;
	float broad = texture(noise, world.xz * 0.07 + world.y * 0.05).r * 2.0 - 1.0;
	float light = (COLOR.a - 0.5) * 2.0 + (leaf.r - 0.5) * 1.7 + 0.2 * broad;
	float warmth = (leaf.g - 0.5) * 2.0;
	vec3 color = COLOR.rgb * vec3(1.0 + 0.13 * warmth, 1.0 + 0.02 * warmth, 1.0 - 0.16 * warmth);
	color = mix(color, mix(vec3(0.55, 0.36, 0.22), vec3(0.96, 0.9, 0.92), smoothstep(0.7, 1.0, leaf.b)), smoothstep(0.1, 0.4, leaf.b));
	ALBEDO = drained(painted(linear(color), light));
	NORMAL = FRONT_FACING ? NORMAL : -NORMAL;
	ROUGHNESS = 1.0;
	SPECULAR = 0.0;
	FOG = mist(world, CAMERA_POSITION_WORLD);
}

void light() {
	float facing = dot(NORMAL, LIGHT);

	if (LIGHT_IS_DIRECTIONAL) {
		float lit = smoothstep(-0.75, 0.75, facing) * mix(0.3, 1.0, smoothstep(0.1, 0.9, ATTENUATION));
		// The sun shines through the leaves it stands behind.
		float through = pow(max(dot(-LIGHT, VIEW), 0.0), 3.0) * 0.35;
		DIFFUSE_LIGHT += (sunlit(ALBEDO, lit, depth) + through) * LIGHT_COLOR / PI;
	} else {
		DIFFUSE_LIGHT += smoothstep(-0.5, 0.6, facing) * ATTENUATION * LIGHT_COLOR / PI;
	}
}
