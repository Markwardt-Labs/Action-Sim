shader_type spatial;
render_mode unshaded, cull_disabled, world_vertex_coords, depth_draw_always, shadows_disabled;

#include "res://Shaders/Painted.gdshaderinc"
#include "res://Shaders/Place.gdshaderinc"

// Still water, painted: one sees down into it where it is shallow, and further out it holds the colors of the sky and the shapes of the shore. The shapes come from a map of what stands how high, so that they are there even when what they reflect is out of the picture.
uniform sampler2D screen : hint_screen_texture, filter_linear, repeat_disable;
uniform sampler2D depths : hint_depth_texture, filter_nearest, repeat_disable;
uniform sampler2D shapes : filter_linear, repeat_disable;
uniform vec4 shapes_area = vec4(0.0, 0.0, 1.0, 1.0);
uniform float has_shapes = 0.0;
uniform vec3 deep_color : source_color = vec3(0.16, 0.3, 0.38);
uniform vec3 shallow_color : source_color = vec3(0.4, 0.55, 0.5);
uniform vec3 sky_low : source_color = vec3(0.9, 0.85, 0.8);
uniform vec3 sky_high : source_color = vec3(0.5, 0.65, 0.8);
// How bright the light of the hour is.
uniform vec3 daylight : source_color = vec3(1.0);
// Where the eye was when what is reflected was seen, which is a while ago when reflections come late.
uniform vec3 late_eye = vec3(0.0);
uniform float lateness = 0.0;
// Where rings run out from and how strong they are.
uniform vec3 rings = vec3(0.0, 0.0, 0.0);
uniform float ring_age = 0.0;
uniform float flow = 0.0;

varying vec3 world;
varying float along;

void vertex() {
	world = VERTEX;
	along = UV.y;
	VERTEX = folded(world);
}

float surface(vec2 at, float time) {
	float broad = texture(noise, at * vec2(0.021, 0.034) + vec2(time * 0.004, time * 0.0023)).r;
	float fine = texture(noise, at * vec2(0.09, 0.14) - vec2(time * 0.011, time * 0.006)).r;
	return broad * 0.6 + fine * 0.4;
}

float ripple(vec2 at) {
	float reach = distance(at, rings.xy);
	float front = ring_age * 21.0;
	float behind = front - reach;
	return sin(behind * 0.85) * smoothstep(0.0, 3.0, behind) * smoothstep(46.0, 8.0, behind) * smoothstep(240.0, 60.0, reach) * rings.z;
}

// What stands behind a place of the water, as a color and how much of it there is.
vec4 reflected(vec3 from, vec3 way) {
	float reach = 1.2;
	vec4 found = vec4(0.0);

	for (int step = 0; step < 26; step++) {
		vec3 at = from + way * reach;
		vec2 spot = (at.xz - shapes_area.xy) / shapes_area.zw;

		if (at.y > 34.0 || spot.x < 0.0 || spot.y < 0.0 || spot.x > 1.0 || spot.y > 1.0) {
			break;
		}

		vec4 shape = textureLod(shapes, spot, 0.0);
		float height = shape.a * 36.0;

		if (height > at.y + 0.1) {
			vec3 color = linear(shape.rgb);
			vec4 haze = mist(at, from);

			// What hardly stands out of the water is left out, and an edge is met softly, since the steps are long.
			float cover = smoothstep(0.0, 1.3, height - at.y) * smoothstep(1.0, 2.4, height) * (1.0 - found.a);
			found += vec4(mix(color * daylight, haze.rgb, haze.a) * cover, cover);

			if (found.a > 0.96) {
				break;
			}
		}

		reach += 0.5 + reach * 0.155;
	}

	return vec4(found.rgb / max(found.a, 0.001), found.a);
}

void fragment() {
	vec2 run = flow > 0.0 ? vec2(UV.x * 2.4, along - TIME * flow) : world.xz;
	float time = TIME * (1.0 - 0.6 * lateness);
	float here = surface(run, time);
	vec2 slope = vec2(surface(run + vec2(0.35, 0.0), time) - here, surface(run + vec2(0.0, 0.35), time) - here);
	float ring = rings.z > 0.0 ? ripple(world.xz) : 0.0;
	vec2 outward = normalize(world.xz - rings.xy + 0.001);
	// Far away the waves are too small to be told apart.
	slope *= mix(1.0, 0.35, smoothstep(24.0, 110.0, length(world - CAMERA_POSITION_WORLD)));
	// While the ground shakes the water shivers.
	slope += tremor * 0.16 * vec2(sin(world.x * 5.3 + TIME * 41.0) * cos(world.z * 4.1 - TIME * 33.0), cos(world.x * 4.6 - TIME * 37.0) * sin(world.z * 5.7 + TIME * 45.0)) * smoothstep(90.0, 8.0, length(world - CAMERA_POSITION_WORLD));
	vec3 up = normalize(vec3(-slope.x * 2.2 - outward.x * ring * 0.12, 1.0, -slope.y * 2.2 - outward.y * ring * 0.12));
	vec3 path = world - CAMERA_POSITION_WORLD;
	vec3 look = normalize(path);

	// How much water one looks through.
	float raw = texture(depths, SCREEN_UV).r;
	vec4 behind = INV_PROJECTION_MATRIX * vec4(SCREEN_UV * 2.0 - 1.0, raw, 1.0);
	float ground = -behind.z / behind.w;
	float surface_depth = -VERTEX.z;
	float column = max(ground - surface_depth, 0.0);
	vec2 bent = SCREEN_UV + slope * 0.09 * clamp(column, 0.0, 1.0) + outward * ring * 0.004;
	vec4 bent_behind = INV_PROJECTION_MATRIX * vec4(bent * 2.0 - 1.0, texture(depths, bent).r, 1.0);
	float bent_column = max(-bent_behind.z / bent_behind.w - surface_depth, 0.0);
	bent = bent_column > 0.05 ? bent : SCREEN_UV;
	float sunk = min(column, mix(column, bent_column, 0.5)) * max(-look.y, 0.12);
	vec3 below = texture(screen, bent).rgb * mix(vec3(1.0), linear(vec3(0.72, 0.86, 0.84)), smoothstep(0.0, 0.8, sunk));
	float murk = 1.0 - exp(-sunk * 1.5);
	vec3 body = mix(shallow_color, deep_color, smoothstep(0.2, 2.4, sunk + (here - 0.5) * 0.8)) * daylight;
	vec3 color = mix(below, body, murk);

	// What the water mirrors. When reflections come late they are those of where the eye was, and they swim.
	vec3 seen = normalize(world - mix(CAMERA_POSITION_WORLD, late_eye, lateness));
	vec3 mirror = reflect(seen, up);
	mirror.x += lateness * 0.1 * sin(TIME * 0.7 + world.z * 0.05);
	mirror.y = max(abs(mirror.y), 0.012);
	mirror = normalize(mirror);
	vec3 air = mix(sky_low, sky_high, smoothstep(0.02, 0.62, mirror.y));
	air = mix(air, mist_glow, pow(max(dot(mirror, mist_sun), 0.0), 9.0) * 0.6);

	if (has_shapes > 0.5) {
		vec4 shape = reflected(world, mirror);
		air = mix(air, shape.rgb * 0.86, shape.a * 0.88);
	}

	float grazing = pow(1.0 - clamp(-look.y, 0.0, 1.0), 3.2);
	float shine = clamp(0.16 + 0.8 * grazing, 0.0, 0.93) * smoothstep(0.0, 0.18, sunk + 0.03);
	color = mix(color, air, shine);

	// Long light strokes where the surface tips toward the sky, broken up like those of a brush.
	float stroke = texture(noise, run * vec2(0.055, 0.21) + vec2(time * 0.008, time * 0.003)).r;
	float streak = smoothstep(0.62, 0.7, stroke + slope.y * 1.6) * smoothstep(120.0, 12.0, length(path));
	color = mix(color, mix(air, sky_low, 0.6) * 1.08, streak * 0.24 * smoothstep(5.0, 34.0, length(path)) * smoothstep(0.62, 0.2, -look.y));
	// Toward the sun the water glitters in small points that come and go.
	if (weather_life * sunshine > 0.01) {
		float one = texture(noise, run * vec2(0.34, 0.52) + vec2(TIME * 0.021, TIME * 0.013)).r;
		float two = texture(noise, run * vec2(0.47, 0.61) - vec2(TIME * 0.017, TIME * 0.025)).r;
		float toward = pow(max(dot(normalize(mirror.xz), normalize(mist_sun.xz + vec2(0.0001))), 0.0), 6.0);
		float glint = smoothstep(0.45, 0.55, one * two) * toward * smoothstep(3.0, 9.0, length(path)) * smoothstep(150.0, 40.0, length(path));
		color += mix(mist_glow, vec3(1.0), 0.5) * daylight * glint * smoothstep(0.1, 0.5, sunk) * sunshine * weather_life * 1.1;
	}

	color += air * max(ring, 0.0) * 0.34;
	color *= 1.0 - 0.24 * max(-ring, 0.0);

	// A pale line follows the shore and stands around every post.
	float wash = texture(noise, world.xz * 0.23 + vec2(TIME * 0.012)).r;
	float edge = column * max(-look.y, 0.25);
	float foam = smoothstep(0.17, 0.05, edge + (wash - 0.5) * 0.2) * 0.62 + smoothstep(0.05, 0.02, abs(edge - 0.32 - 0.06 * sin(TIME * 0.6 + wash * 9.0) - (wash - 0.5) * 0.3)) * 0.26;
	color = mix(color, mix(sky_low, vec3(0.9, 0.92, 0.9) * daylight, 0.6), foam * smoothstep(0.001, 0.02, column) * smoothstep(90.0, 30.0, length(path)));

	// Water that hangs overhead mirrors nothing but the dark of the sky.
	color = mix(color, air_middle * 0.8, smoothstep(25.0, 105.0, folding.y - world.x) * folding.x * 0.8);
	vec4 haze = left(world, CAMERA_POSITION_WORLD, mist(world, CAMERA_POSITION_WORLD));

	if (haze.a < 0.0) {
		discard;
	}

	ALBEDO = mix(mix(color, drained(color), 0.8), haze.rgb, haze.a);
	FOG = vec4(0.0);
}
