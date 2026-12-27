shader_type spatial;
render_mode cull_back, ambient_light_disabled, world_vertex_coords;

#include "res://Shaders/Painted.gdshaderinc"
#include "res://Shaders/Place.gdshaderinc"
#include "res://Shaders/Meadow.gdshaderinc"

// The ground of a place. What it is covered with comes from two maps, or from the corners of a piece that has none: how much of it is cobbled, trodden or wet and how much shade lies on it, and where leaves have fallen, how dry the grass is and where rock shows.
uniform sampler2DArray pictures : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D cover : filter_linear, repeat_disable;
uniform sampler2D growth : filter_linear, repeat_disable;
uniform vec4 area = vec4(0.0, 0.0, 1.0, 1.0);
uniform float mapped = 0.0;
// Whether it is the bed of the mere, where sand lies instead of grass.
uniform float bed = 0.0;
// How much light falls on it through the water overhead.
uniform float drowned = 0.0;
uniform float depth = 0.62;

varying vec3 world;
varying vec3 way;
varying vec4 own_cover;
varying vec2 own_growth;

void vertex() {
	world = VERTEX;
	way = NORMAL;
	own_cover = COLOR;
	own_growth = UV2;
	VERTEX = folded(world);
}

vec4 picture(float layer, vec2 at) {
	return texture(pictures, vec3(at, layer));
}

// How much of something lies here, when its edge follows the picture rather than the map.
float laid(float amount, float height, float wander) {
	return smoothstep(0.36, 0.64, amount + (height - 0.5) * 0.7 + wander * 0.3);
}

void fragment() {
	vec2 at = world.xz;
	vec2 spot = (at - area.xy) / area.zw;
	vec4 covered = mix(own_cover, texture(cover, spot), mapped);
	vec4 grown = mix(vec4(own_growth, 0.0, covered.b), texture(growth, spot), mapped);
	float broad = texture(noise, at * 0.021).r * 2.0 - 1.0;
	float middle = texture(noise, at * 0.083 + 0.4).r * 2.0 - 1.0;
	float small = texture(noise, at * 0.31 + 0.7).r * 2.0 - 1.0;
	float steep = 1.0 - normalize(way).y;

	// Two sizes of the same picture hide that it repeats, and its blades say where one color of the meadow ends and the next begins.
	vec4 grass = mix(picture(12.0, at / 4.2), picture(12.0, at.yx / 9.7 + 0.31), 0.35 + 0.2 * small);
	vec4 tufts = picture(12.0, at.yx / 1.9 + 0.17);
	float blades = clamp(0.5 + (grass.a - 0.5) * 1.6 + (texture(noise, at * vec2(0.9, 0.35) + 0.2).r - 0.5) * 0.7, 0.0, 1.0);
	vec3 green = meadow(at, grown.g, blades);
	vec4 sand = picture(15.0, at / 5.0);
	vec4 mud = picture(16.0, at / 4.0);
	vec4 earth = picture(13.0, at / 3.4);
	vec4 stones = picture(11.0, at / 2.3);
	vec4 litter = picture(14.0, at / 2.4);
	vec3 color = mix(green * mix(vec3(0.5), grass.rgb, 0.8), mix(vec3(0.74, 0.67, 0.53), vec3(0.56, 0.58, 0.47), smoothstep(-0.1, 0.55, broad + middle * 0.6)) * sand.rgb, bed);
	float light = mix((grass.a - 0.5) * 1.6 + (tufts.a - 0.5) * 1.3 + (blades - 0.5) * 0.5 - 0.16, (sand.a - 0.5) * 2.0, bed) + 0.2 * broad + 0.16 * middle;

	float wet = laid(covered.b, mud.a, middle);
	// Up the beach the sand is pale and dry, toward the water dark and damp. Mud is only where a stream has left it.
	float damp = smoothstep(0.7, 0.93, covered.b + small * 0.07 + middle * 0.04);
	float muddy = smoothstep(0.35, 0.7, grown.a + small * 0.1);
	vec3 shore = mix(mix(vec3(0.82, 0.71, 0.5), vec3(0.75, 0.63, 0.43), 0.5 + middle * 0.6), vec3(0.6, 0.49, 0.34), damp) * sand.rgb;
	shore = mix(shore, vec3(0.45, 0.4, 0.36) * mud.rgb, muddy);
	color = mix(color, shore, wet);
	light = mix(light, mix((sand.a - 0.5) * (1.5 - damp * 0.5), (mud.a - 0.5) * 2.0, muddy) + 0.14 * middle, wet);

	float trodden = laid(covered.g, earth.a, small);
	color = mix(color, mix(vec3(0.66, 0.54, 0.4), vec3(0.74, 0.62, 0.46), 0.5 + middle * 0.5) * earth.rgb, trodden);
	light = mix(light, (earth.a - 0.5) * 2.0 + 0.16 * broad, trodden);

	float paved = laid(covered.r * smoothstep(0.34, 0.2, steep), stones.a, small * 0.8);
	color = mix(color, mix(vec3(0.66, 0.6, 0.55), vec3(0.6, 0.58, 0.62), 0.5 + broad * 0.5) * stones.rgb, paved);
	light = mix(light, (stones.a - 0.5) * 2.0 + 0.18 * broad + 0.14 * middle, paved);

	// Away from the trees the wind has left single leaves, in drifts.
	float strewn = smoothstep(0.15, 0.7, broad * 0.6 + middle * 0.8) * 0.4 * mapped * (1.0 - bed);
	float fallen = laid(max(grown.r * 0.86, strewn), litter.a, small) * (1.0 - wet * 0.8);
	color = mix(color, vec3(0.92, 0.74, 0.5) * litter.rgb, fallen);
	light = mix(light, (litter.a - 0.5) * 2.0 + 0.16 * middle, fallen);

	vec3 side = pow(abs(normalize(way)), vec3(3.0));
	vec4 rock = (picture(17.0, world.zy / 3.0) * side.x + picture(17.0, at / 3.0) * side.y + picture(17.0, world.xy / 3.0) * side.z) / (side.x + side.y + side.z);
	float bare = smoothstep(0.3, 0.46, steep + (rock.a - 0.5) * 0.3 + small * 0.06 + grown.b * 0.5) * (1.0 - paved);
	color = mix(color, mix(vec3(0.56, 0.5, 0.47), vec3(0.5, 0.49, 0.42), 0.5 + middle * 0.5) * rock.rgb, bare);
	light = mix(light, (rock.a - 0.5) * 2.0 + 0.1 * broad, bare);

	if (drowned > 0.0) {
		float one = abs(texture(noise, at * 0.09 + vec2(TIME * 0.011, TIME * 0.007)).r - 0.5);
		float two = abs(texture(noise, at * 0.13 + 0.4 - vec2(TIME * 0.009, -TIME * 0.012)).r - 0.5);
		light += drowned * (pow(1.0 - clamp((one + two) * 3.0, 0.0, 1.0), 2.0) * 0.95 - 0.14);
	}

	light -= covered.a * 0.85 + clouded(world) * 0.36;
	ALBEDO = drained(painted(linear(color * 2.0), light));
	ROUGHNESS = 1.0;
	SPECULAR = 0.0;
	FOG = left(world, CAMERA_POSITION_WORLD, mist(world, CAMERA_POSITION_WORLD));

	if (FOG.a < 0.0) {
		discard;
	}
}

void light() {
	if (LIGHT_IS_DIRECTIONAL) {
		float lit = smoothstep(-0.05, 0.62, dot(NORMAL, LIGHT)) * smoothstep(0.08, 0.92, ATTENUATION);
		DIFFUSE_LIGHT += sunlit(ALBEDO, lit, depth) * LIGHT_COLOR / PI;
	} else {
		DIFFUSE_LIGHT += smoothstep(-0.2, 0.4, dot(NORMAL, LIGHT)) * ATTENUATION * LIGHT_COLOR / PI;
	}
}
