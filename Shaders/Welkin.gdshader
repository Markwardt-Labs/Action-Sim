shader_type sky;

// The sky of the story: three bands of color above the mist, a sun or a moon, stars, clouds laid on with a broad brush, and what is wrong with it. Cracks run out from one place of it like those in a window, and there it breaks: pieces fall out, and behind them is the void.
uniform vec3 top_color : source_color = vec3(0.4, 0.58, 0.78);
uniform vec3 middle_color : source_color = vec3(0.66, 0.78, 0.86);
uniform vec3 low_color : source_color = vec3(0.92, 0.9, 0.84);
uniform vec3 mist_color : source_color = vec3(0.86, 0.84, 0.86);
uniform vec3 mist_glow : source_color = vec3(1.0, 0.88, 0.7);
uniform vec3 cloud_light : source_color = vec3(1.0, 0.97, 0.9);
uniform vec3 cloud_shade : source_color = vec3(0.66, 0.7, 0.82);
uniform vec3 sun_way = vec3(0.3, 0.6, 0.7);
uniform vec3 moon_way = vec3(-0.4, 0.5, -0.76);
uniform float sun = 1.0;
uniform float moon = 0.0;
uniform float stars = 0.0;
uniform float clouds = 0.5;
uniform float cracks = 0.0;
uniform float broken = 0.0;
// How far it is pressed in by what is behind it, the seconds since it was struck or has burst, and how brightly it flashes.
uniform float strain = 0.0;
uniform float struck = -1.0;
uniform float flash = 0.0;
uniform float shimmer = 0.0;
uniform float hollow = 0.0;
uniform float emptiness = 0.0;
// Where the town that has been left behind still glows in the void, and how wide, as the tangent of half its angle.
uniform vec3 home_way = vec3(0.0, 0.0, -1.0);
uniform float home_size = 0.0;
// How much one is under the surface of the mere.
uniform float drowned = 0.0;
// Where the sky breaks and how wide the hole is, as the tangent of half its angle.
uniform vec3 hole_way = vec3(0.4, 0.4, -0.8);
uniform float hole_size = 0.5;
uniform sampler2D noise : repeat_enable, filter_linear_mipmap;

// The noise without the kinks that show between its points when it is spread over half the sky.
float broad(vec2 at) {
	vec2 size = vec2(textureSize(noise, 0));
	at = at * size - 0.5;
	vec2 cell = floor(at);
	vec2 off = at - cell;
	vec2 off2 = off * off;
	vec2 off3 = off2 * off;
	vec2 w0 = (1.0 - off) * (1.0 - off) * (1.0 - off) / 6.0;
	vec2 w1 = (4.0 - 6.0 * off2 + 3.0 * off3) / 6.0;
	vec2 w3 = off3 / 6.0;
	vec2 near = w0 + w1;
	vec2 far = 1.0 - near;
	vec2 one = (cell - 0.5 + w1 / near) / size;
	vec2 two = (cell + 1.5 + w3 / far) / size;
	return (texture(noise, one).r * near.x + texture(noise, vec2(two.x, one.y)).r * far.x) * near.y + (texture(noise, vec2(one.x, two.y)).r * near.x + texture(noise, two).r * far.x) * far.y;
}

float roll(vec3 cell) {
	cell = fract(cell * 0.3183099 + vec3(0.71, 0.113, 0.419));
	cell *= 17.0;
	return fract(cell.x * cell.y * cell.z * (cell.x + cell.y + cell.z));
}

vec2 scatter(vec2 cell) {
	return fract(sin(vec2(dot(cell, vec2(127.1, 311.7)), dot(cell, vec2(269.5, 183.3)))) * 43758.5453);
}

float starlight(vec3 look, float count, float share, float size) {
	vec3 grid = look * count;
	vec3 cell = floor(grid);
	float seed = roll(cell);
	float spark = smoothstep(size, 0.0, length(fract(grid) - 0.5)) * step(1.0 - share, seed);
	return spark * (0.65 + 0.35 * sin(TIME * (0.6 + seed * 2.0) + seed * 40.0)) * (0.4 + 0.6 * fract(seed * 91.0));
}

// The colors that burn between the worlds, one after the other and around again.
vec3 dye(float at) {
	float place = fract(at) * 6.0;
	vec3 colors[6] = vec3[](vec3(0.95, 0.09, 0.5), vec3(0.42, 0.1, 1.0), vec3(0.05, 0.34, 1.0), vec3(0.02, 0.8, 0.72), vec3(1.0, 0.52, 0.1), vec3(1.0, 0.2, 0.24));
	int from = int(place);
	return mix(colors[from], colors[(from + 1) % 6], smoothstep(0.15, 0.85, fract(place)));
}

// The noise laid around everything from three sides, so that none of it is mirrored or drawn together at a pole.
float wrapped(vec3 at, vec3 share, float scale, vec2 move) {
	return texture(noise, at.zy * scale + move).r * share.x + texture(noise, at.xz * scale + 0.3 + move).r * share.y + texture(noise, at.xy * scale + 0.6 - move).r * share.z;
}

// A place on a round picture that hangs out there, in its own radii, and whether it is on the side one looks to.
vec3 hung(vec3 look, vec3 axis, float size) {
	vec3 side = normalize(cross(axis, vec3(0.0, 1.0, 0.0)));
	float ahead = dot(look, axis);
	return vec3(dot(look, side), dot(look, cross(side, axis)), ahead) / vec3(size * max(ahead, 0.1), size * max(ahead, 0.1), 1.0);
}

// Stars in every color, the largest of them with rays.
vec3 jewels(vec3 look, float count, float share, float size, float rays) {
	vec3 grid = look * count;
	float seed = roll(floor(grid));

	if (seed < 1.0 - share) {
		return vec3(0.0);
	}

	vec3 off = fract(grid) - 0.5;
	vec3 side = normalize(cross(look, vec3(0.0, 1.0, 0.0)));
	vec2 at = vec2(dot(off, side), dot(off, cross(side, look)));
	float own = fract(seed * 917.0);
	float deep = smoothstep(0.42, 0.0, abs(dot(off, look)));
	float blink = 0.62 + 0.38 * sin(TIME * (0.7 + own * 3.0) + own * 40.0);
	float spark = smoothstep(size, 0.0, length(at)) + smoothstep(size * 3.2, 0.0, length(at)) * 0.16;
	spark += rays * (exp(-abs(at.x) * 150.0 - abs(at.y) * 11.0) + exp(-abs(at.y) * 150.0 - abs(at.x) * 11.0)) * 0.8;
	return mix(vec3(1.0), dye(own * 5.0) + 0.25, 0.55) * spark * deep * blink * (0.45 + 0.75 * fract(seed * 331.0));
}

// A wheel of stars, far off and at a slant.
vec3 galaxy(vec3 look, vec3 axis, float size, float slant, float turn, vec3 color) {
	vec3 at = hung(look, axis, size);

	if (at.z < 0.5 || dot(at.xy, at.xy) > 16.0) {
		return vec3(0.0);
	}

	vec2 flat_at = vec2(at.x * cos(turn) - at.y * sin(turn), (at.x * sin(turn) + at.y * cos(turn)) * slant);
	float far = length(flat_at);
	float around = atan(flat_at.y, flat_at.x);
	float arms = pow(0.5 + 0.5 * cos(around * 2.0 + log(far + 0.06) * 4.6 - TIME * 0.05), 2.0);
	float grain = texture(noise, flat_at * 0.7).r;
	vec3 disc = mix(color, vec3(1.0, 0.86, 0.7), exp(-far * 3.0)) * exp(-far * 1.9) * (0.16 + arms * (0.4 + grain)) * smoothstep(3.6, 1.0, far);
	return disc + vec3(1.0, 0.9, 0.78) * exp(-far * far * 26.0);
}

// Another world in its own veil: a globe with weather on it, a bright rim and, if it has one, a ring.
vec3 globe(vec3 color, vec3 look, vec3 axis, float size, vec3 warm, vec3 cold, float ring) {
	vec3 at = hung(look, axis, size);
	float far = length(at.xy);

	if (at.z < 0.5 || far > 4.0) {
		return color;
	}

	float cover = smoothstep(1.0, 0.97, far);
	vec3 bulge = vec3(at.xy, sqrt(max(1.0 - far * far, 0.0)));
	float weather = texture(noise, vec2(bulge.x * 0.3 + TIME * 0.004, bulge.y * 0.9)).r;
	float lit = smoothstep(-0.35, 0.95, dot(bulge, normalize(vec3(-0.6, 0.55, 0.5))));
	vec3 ground = mix(cold, warm, smoothstep(0.36, 0.64, weather + 0.12 * sin(bulge.y * 9.0))) * (0.1 + 0.9 * lit);
	ground += mix(warm, vec3(1.0), 0.5) * pow(1.0 - bulge.z, 3.0) * 0.6;
	float slope = at.x * 0.34 + at.y * 1.0;
	float wide = length(vec2(at.x - at.y * 0.34, slope * 3.4));
	float band = smoothstep(1.32, 1.4, wide) * smoothstep(2.3, 2.1, wide) * (0.45 + 0.55 * texture(noise, vec2(wide * 1.7, 0.2)).r) * ring;
	color += mix(warm, cold, 0.4) * exp(-max(far - 1.0, 0.0) * 4.5) * 0.34;
	color = mix(color, mix(warm, vec3(1.0), 0.35), band * 0.75 * step(0.0, slope));
	color = mix(color, ground, cover);
	return mix(color, mix(warm, vec3(1.0), 0.35), band * 0.85 * step(slope, 0.0));
}

// A great wheel of light around a star, the way the oldest maps draw the heavens: circles, marks and slow rays.
vec3 wheel(vec3 look, vec3 axis, float size, vec3 color) {
	vec3 at = hung(look, axis, size);
	float far = length(at.xy);

	if (at.z < 0.4 || far > 3.4) {
		return vec3(0.0);
	}

	float around = atan(at.y, at.x);
	float turn = TIME * 0.02;
	float lines = smoothstep(0.022, 0.0, abs(far - 1.0)) + smoothstep(0.014, 0.0, abs(far - 1.09)) * 0.7 + smoothstep(0.016, 0.0, abs(far - 1.62)) * 0.6 + smoothstep(0.02, 0.0, abs(far - 2.5)) * 0.35;
	float marks = smoothstep(0.8, 0.95, cos((around + turn) * 24.0)) * smoothstep(1.09, 1.11, far) * smoothstep(1.24, 1.22, far);
	marks += smoothstep(0.07, 0.03, length(vec2(far - 1.42, sin((around - turn * 1.6) * 6.0) * 0.24))) * 1.2;
	float petals = smoothstep(0.05, 0.0, abs(far - 0.56 - 0.3 * abs(sin((around + turn * 2.0) * 4.0)))) * 0.45;
	float rays = pow(0.5 + 0.5 * cos((around - turn) * 16.0), 6.0) * exp(-far * 1.3) * 0.5;
	return color * ((lines + marks + petals) * 0.62 * (0.75 + 0.25 * sin(TIME * 0.6 + around * 3.0)) + rays) + mix(color, vec3(1.0), 0.7) * (exp(-far * far * 30.0) * 1.5 + exp(-far * 3.4) * 0.35);
}

// A curtain of light that winds all the way around, sharp below and drawn up into rays above.
vec3 curtain(vec3 look, vec3 axis, float bend, float number) {
	vec3 side = normalize(cross(axis, vec3(0.31, 0.2, 0.93)));
	float around = atan(dot(look, side), dot(look, cross(side, axis)));
	float height = dot(look, axis) + bend + 0.06 * sin(around * 3.0 + TIME * 0.11 + number) + 0.025 * sin(around * 8.0 - TIME * 0.17);
	float rays = texture(noise, vec2(around * 0.48 + TIME * 0.006, number * 0.37)).r * 0.6 + texture(noise, vec2(around * 1.91 - TIME * 0.011, number * 0.61)).r * 0.4;
	float body = height > 0.0 ? exp(-height * mix(16.0, 4.6, smoothstep(0.34, 0.66, rays))) : exp(height * 46.0);
	return mix(dye(number * 0.29 + 0.5), dye(number * 0.29 + 0.72), smoothstep(0.0, 0.3, height)) * body * smoothstep(0.3, 0.68, rays);
}

// A light that shoots across everything with a long tail behind it.
vec3 comet(vec3 look, float number) {
	vec3 axis = normalize(vec3(sin(number * 2.3), 0.9 * cos(number * 1.7), cos(number * 3.1)));
	vec3 side = normalize(cross(axis, vec3(0.2, 0.9, 0.3)));
	float turn = TIME * (0.11 + 0.05 * fract(number * 0.7)) + number * 1.9;
	vec3 ahead = cross(axis, side);
	vec3 head = normalize(side * cos(turn) + ahead * sin(turn) + axis * 0.3 * sin(number * 4.0));
	vec3 way = ahead * cos(turn) - side * sin(turn);
	vec3 off = look - head;
	float along = dot(off, way);
	float beside = length(off - way * along);
	float tail = along < 0.0 ? exp(along * 7.0) * exp(-beside * beside / (0.000012 + 0.0009 * along * along)) : 0.0;
	return (dye(number * 0.21 + 0.4) + 0.35) * (tail * 0.75 + exp(-dot(off, off) * 9000.0) * 1.6) * step(0.0, dot(look, head));
}

// What lies between the worlds: burning clouds of every color that tear at each other, curtains and wheels of light, other worlds in their veils, and stars beyond number.
vec3 void_color(vec3 look) {
	vec3 share = pow(abs(look), vec3(3.0));
	share /= share.x + share.y + share.z;
	vec2 slow = vec2(TIME * 0.0024, TIME * 0.0015);
	float veil = broad(look.zy * vec2(0.13, 0.24) + slow) * share.x + broad(look.xz * 0.19 + 0.3 + slow) * share.y + broad(look.xy * vec2(0.13, 0.24) + 0.6 - slow) * share.z;
	vec3 bent = look + (veil - 0.5) * vec3(0.9, -0.7, 0.8);
	float other = wrapped(bent, share, 0.34, slow * 1.7);
	vec3 torn = bent + (other - 0.5) * vec3(-0.4, 0.5, 0.45);
	float puffs = wrapped(torn, share, 2.7, slow * 3.0);
	float fine = wrapped(torn, share, 1.05, -slow * 2.6) * 0.72 + puffs * 0.28;
	float thread = 1.0 - abs((wrapped(torn, share, 0.62, slow * 2.2 + 0.4) + (puffs - 0.5) * 0.16) * 2.0 - 1.0);
	float dust = wrapped(torn, share, 0.8, 0.7 - slow);
	float gas = smoothstep(0.38, 0.7, veil * 0.36 + other * 0.32 + fine * 0.32);
	float hue = veil * 2.1 + other * 1.2 + look.y * 0.12 + TIME * 0.0016;
	// Something flares up deep in the clouds now here, now there.
	float flare = pow(0.5 + 0.5 * sin(TIME * 0.8 + other * 30.0 + veil * 14.0), 8.0) * gas;

	vec3 color = mix(vec3(0.007, 0.004, 0.028), vec3(0.03, 0.014, 0.09), smoothstep(0.3, 0.68, veil));
	color += dye(hue) * gas * (0.3 + gas) * (0.12 + fine * 0.62);
	color += dye(hue + 0.3) * pow(smoothstep(0.7, 1.0, thread), 2.0) * (0.05 + gas * 0.42) * smoothstep(0.3, 0.62, puffs);
	color += mix(dye(hue + 0.12), vec3(1.0, 0.92, 0.85), 0.6) * (pow(gas * smoothstep(0.34, 0.76, fine), 4.0) * 0.55 + flare * 0.12);
	color *= 1.0 - 0.78 * smoothstep(0.52, 0.7, dust) * smoothstep(0.1, 0.7, gas);

	color += curtain(look, normalize(vec3(0.22, 0.95, -0.12)), (veil - 0.5) * 0.9 + 0.1, 1.0) * 0.32;
	color += curtain(look, normalize(vec3(-0.5, 0.72, 0.42)), (other - 0.5) * 0.5 - 0.16, 3.0) * 0.32;

	float clear = 1.0 - 0.6 * gas;
	color += (jewels(look, 58.0, 0.075, 0.17, 0.0) * 0.8 + jewels(look.zxy, 27.0, 0.05, 0.13, 0.0) * 1.1) * clear;
	color += jewels(look.yzx, 9.0, 0.12, 0.05, 1.0) * 1.3;

	color += galaxy(look, normalize(vec3(0.94, 0.3, 0.18)), 0.17, 2.4, 0.5, vec3(0.35, 0.5, 1.0)) * 0.9;
	color += galaxy(look, normalize(vec3(-0.72, 0.42, -0.55)), 0.13, 1.7, -0.7, vec3(1.0, 0.32, 0.62)) * 0.9;
	color += galaxy(look, normalize(vec3(0.3, 0.55, 0.78)), 0.1, 3.0, 1.2, vec3(0.3, 0.95, 0.85)) * 0.9;
	color += wheel(look, normalize(vec3(-0.9, 0.2, 0.36)), 0.2, vec3(1.0, 0.74, 0.36)) * 0.8;
	color += wheel(look, normalize(vec3(0.42, 0.26, 0.87)), 0.27, vec3(0.62, 0.78, 1.0)) * 0.7;
	color = globe(color, look, normalize(vec3(0.9, 0.06, -0.42)), 0.095, vec3(1.0, 0.56, 0.3), vec3(0.5, 0.1, 0.42), 1.0);
	color = globe(color, look, normalize(vec3(-0.97, -0.08, -0.2)), 0.07, vec3(0.45, 1.0, 0.8), vec3(0.04, 0.2, 0.5), 0.0);
	color = globe(color, look, normalize(vec3(-0.36, 0.24, 0.9)), 0.06, vec3(0.95, 0.75, 1.0), vec3(0.3, 0.12, 0.6), 1.0);
	color = globe(color, look, normalize(vec3(0.75, -0.3, 0.6)), 0.05, vec3(0.6, 0.85, 1.0), vec3(0.1, 0.2, 0.6), 0.0);

	for (int number = 0; number < 5; number++) {
		color += comet(look, float(number));
	}

	return color;
}

// How the light plays on the underside of water: a net of bright lines that never stands still.
float netted(vec2 at) {
	float one = abs(texture(noise, at + vec2(TIME * 0.006, TIME * 0.004)).r - 0.5);
	float two = abs(texture(noise, at * 1.37 + 0.37 - vec2(TIME * 0.005, -TIME * 0.007)).r - 0.5);
	return pow(1.0 - clamp(min(one, two) * 7.0, 0.0, 1.0), 2.5) * 0.7 + pow(1.0 - clamp((one + two) * 3.6, 0.0, 1.0), 2.0) * 0.6;
}

// The surface of the mere as seen from its bed, with the bottoms of boats that lie on it.
vec3 surface_color(vec3 look, vec3 color) {
	float height = max(look.y, 0.02);
	vec2 plane = look.xz / height;
	float far = length(plane);
	vec2 wave = (texture(noise, plane * 0.13 + TIME * 0.004).rg - 0.5) * 0.5;
	float net = netted((plane + wave) * 0.22) * smoothstep(7.0, 0.6, far);
	float glare = exp(-pow(length(plane - vec2(0.5, 0.3) + wave * 1.4) * 0.72, 2.0));
	color = mix(color, middle_color * 1.06, smoothstep(5.0, 0.4, far) * 0.55);
	color += (low_color * net * 0.34 + vec3(0.95, 1.0, 0.86) * glare * 0.5) * (0.4 + 0.6 * smoothstep(5.0, 0.5, far));

	for (int index = 0; index < 5; index++) {
		float number = float(index);
		vec2 place = vec2(sin(number * 2.4 + 0.6), cos(number * 1.9 - 0.9)) * (1.1 + number * 0.42) + vec2(sin(TIME * 0.05 + number * 2.0), cos(TIME * 0.04 + number)) * 0.12;
		float turn = number * 1.7 + 0.1 * sin(TIME * 0.09 + number);
		vec2 off = plane + wave * 0.24 - place;
		off = vec2(off.x * cos(turn) - off.y * sin(turn), off.x * sin(turn) + off.y * cos(turn));
		float along = off.x / 0.46;
		float hull = 0.15 * (1.0 - along * along) + (along > 0.0 ? 0.0 : 0.025);
		float cover = abs(along) < 1.0 ? smoothstep(0.0, 0.035, hull - abs(off.y)) : 0.0;
		float keel = smoothstep(0.016, 0.004, abs(off.y));
		color = mix(color, mix(top_color * 0.55, middle_color * 0.62, keel), cover * 0.8 * smoothstep(5.0, 2.0, far));
	}

	return color;
}

const float SPOKES = 13.0;

// Where a piece belongs: the web goes around, so that its last spoke is its first again.
vec2 kept(vec2 cell, float spokes) {
	return vec2(mod(cell.x, spokes), cell.y);
}

// Whether a piece of the sky has fallen out, by where its middle is.
float lost(vec2 cell) {
	vec2 own = kept(cell, SPOKES);
	vec2 middle = cell + 0.15 + 0.7 * scatter(own);
	float reach = exp(middle.y / 2.3) - 0.22;
	float turn = middle.x / SPOKES * TAU;
	return step(length(vec2(cos(turn) * 0.86, sin(turn)) * reach) + (scatter(own + 7.0).x - 0.5) * 0.7, broken) * step(0.02, broken);
}

// The nearest and the second nearest of the scattered middles of the pieces: where the pieces meet there is a crack.
vec4 pieces(vec2 at, float spokes, out vec2 beside) {
	vec2 cell = floor(at);
	vec2 nearest = vec2(0.0);
	vec2 off = vec2(0.0);
	float least = 9.0;

	for (int y = -1; y <= 1; y++) {
		for (int x = -1; x <= 1; x++) {
			vec2 other = cell + vec2(float(x), float(y));
			vec2 away = other + 0.15 + 0.7 * scatter(kept(other, spokes)) - at;
			float distance = dot(away, away);

			if (distance < least) {
				least = distance;
				nearest = other;
				off = away;
			}
		}
	}

	float edge = 9.0;
	beside = nearest;

	for (int y = -2; y <= 2; y++) {
		for (int x = -2; x <= 2; x++) {
			vec2 other = cell + vec2(float(x), float(y));
			vec2 away = other + 0.15 + 0.7 * scatter(kept(other, spokes)) - at;

			if (dot(away - off, away - off) > 0.0001) {
				float between = dot(0.5 * (away + off), normalize(away - off));

				if (between < edge) {
					edge = between;
					beside = other;
				}
			}
		}
	}

	return vec4(nearest, edge, least);
}

// The sky over the town, with everything that is wrong with it.
vec3 world_color(vec3 look) {
	float height = look.y;
	vec3 color = mix(low_color, middle_color, smoothstep(0.0, 0.3, height));
	color = mix(color, top_color, smoothstep(0.18, 0.85, height));

	float toward = max(dot(look, normalize(sun_way)), 0.0);
	color += mist_glow * (pow(toward, 7.0) * 0.22 + pow(toward, 60.0) * 0.24) * sun;
	color = mix(color, vec3(1.0, 0.97, 0.88), smoothstep(0.99885, 0.9993, toward) * sun);

	// The moon is large, a little uneven, and has a wide ring of light.
	vec3 moon_axis = normalize(moon_way);
	float moonward = dot(look, moon_axis);
	vec3 moon_side = normalize(cross(moon_axis, vec3(0.0, 1.0, 0.0)));
	vec2 moon_at = vec2(dot(look, moon_side), dot(look, cross(moon_side, moon_axis))) * 13.5;
	float disc = smoothstep(1.0, 0.95, length(moon_at)) * step(0.0, moonward);
	float seas = texture(noise, moon_at * 0.17 + 0.3).r;
	color += (vec3(0.32, 0.36, 0.55) * pow(max(moonward, 0.0), 26.0) + vec3(0.3, 0.34, 0.44) * pow(max(moonward, 0.0), 220.0)) * moon;
	color = mix(color, mix(vec3(0.96, 0.92, 0.78), vec3(0.72, 0.72, 0.74), smoothstep(0.42, 0.7, seas) * 0.7 + 0.25 * length(moon_at) * length(moon_at)), disc * moon);
	color += vec3(0.86, 0.9, 1.0) * (starlight(look, 70.0, 0.02, 0.24) + starlight(look.zxy, 34.0, 0.012, 0.15) * 1.4) * stars * smoothstep(0.02, 0.35, height) * (1.0 - disc * moon);

	// Clouds in two layers, the lower ones long and close to the mist.
	vec2 plane = look.xz / (max(height, 0.0) + 0.3);
	float drift = TIME * (0.0024 + hollow * 0.004);
	float puff = broad(plane * vec2(0.085, 0.13) + vec2(drift, drift * 0.3)) * 0.62 + broad(plane * 0.31 - vec2(drift * 1.6, 0.0)) * 0.28 + texture(noise, plane * 0.9 + drift).r * 0.1;
	float cover = smoothstep(0.66 - clouds * 0.24, 0.8 - clouds * 0.14, puff + 0.1 * smoothstep(0.35, 0.04, height));
	float lit = smoothstep(0.0, 0.16, puff - broad(plane * vec2(0.085, 0.13) + vec2(drift, drift * 0.3) + normalize(sun_way.xz + 0.001) * 0.035) * 0.62 - 0.17) * 0.7 + 0.3 * toward;
	color = mix(color, mix(cloud_shade, cloud_light, clamp(lit + 0.25 * (1.0 - smoothstep(0.5, 0.8, puff)), 0.0, 1.0)), cover * smoothstep(0.0, 0.12, height) * 0.86 * (1.0 - drowned));
	color = mix(color, color.brg * 0.4 + vec3(0.5, 0.47, 0.6) * dot(color, vec3(0.34)), hollow * 0.16);
	color += vec3(1.0, 0.8, 0.5) * shimmer * 0.09 * smoothstep(0.5, 0.75, texture(noise, plane * 0.2 + vec2(0.0, TIME * 0.02)).r) * smoothstep(0.7, 0.1, height);

	if (cracks > 0.001 || broken > 0.001) {
		vec3 axis = normalize(hole_way);
		float ahead = dot(look, axis);
		vec3 side = normalize(cross(axis, vec3(0.0, 1.0, 0.0)));
		vec3 rise = cross(side, axis);
		vec2 at = vec2(dot(look, side), dot(look, rise)) / max(ahead, 0.08) / hole_size;
		float reach = length(at);
		float turn = atan(at.y, at.x);

		// Rings and spokes, bent a little: the way glass breaks around a blow.
		vec2 web = vec2(turn / TAU * SPOKES, log(reach + 0.22) * 2.3) + (texture(noise, at * 0.12).rg - 0.5) * 0.55;
		vec2 beside;
		vec4 piece = pieces(web, SPOKES, beside);
		float chance = scatter(kept(piece.xy, SPOKES) + 7.0).x;
		float run = cracks * 5.2 * (0.6 + 0.8 * chance);
		float front = ahead > 0.05 ? smoothstep(run, run * 0.6, reach) : 0.0;
		float fine = piece.z * (reach + 0.22);
		// A blow runs out along the cracks, and what presses from behind shines through them.
		float running = struck >= 0.0 && ahead > 0.05 ? exp(-pow((reach - struck * (broken > 0.0 ? 5.5 : 3.2)) / 0.34, 2.0)) * exp(-struck * 1.3) * max(strain, step(0.001, broken)) : 0.0;
		float lit = strain * exp(-reach * 1.5) + running;
		float width = (0.0045 + 0.004 * smoothstep(3.0, 0.5, reach)) * (1.0 + 2.4 * lit);
		float line = smoothstep(width * 2.2, width * 0.5, fine) * front * max(cracks, broken);
		vec2 ignored;
		vec4 frost = pieces(web * 3.0, SPOKES * 3.0, ignored);
		line = max(line, smoothstep(0.012, 0.003, frost.z * (reach + 0.22) / 3.0) * front * cracks * step(chance, 0.24) * 0.4);

		// Pieces near the middle have fallen out, and those at the rim hang askew and catch the light differently.
		float gone = ahead > 0.05 ? lost(piece.xy) : 0.0;
		float rim = ahead > 0.05 ? abs(gone - lost(beside)) : 0.0;
		// Something dark and round comes up behind the sky, with something long below it.
		if (strain > 0.0 && ahead > 0.05) {
			vec2 low = at / (0.16 + 0.5 * strain * strain);
			float shade = smoothstep(1.12, 0.86, length(low - vec2(0.0, 0.3))) + smoothstep(0.5, 0.36, length((low - vec2(0.0, -1.05)) * vec2(1.0, 1.3)));
			color = mix(color, color * vec3(0.2, 0.13, 0.32), clamp(shade, 0.0, 1.0) * smoothstep(0.0, 0.7, strain) * 0.85 * front);
			// The pieces are pushed out of line and catch the light each in its own way.
			color *= 1.0 + (chance - 0.5) * 1.1 * strain * exp(-reach * 1.1) * front;
		}

		float askew = smoothstep(broken * 2.3, broken * 0.8, reach) * broken * (1.0 - gone);
		color = mix(color, color * (0.72 + 0.6 * chance) + vec3(0.09, 0.05, 0.16) * askew, askew * 0.75);
		vec3 behind = gone > 0.5 ? void_color(normalize(look + side * 0.2)) * 0.6 + vec3(0.05, 0.018, 0.09) * smoothstep(0.2, 1.2, reach) : vec3(0.0);
		// The edge of the glass has a thickness, which shines, and the pieces throw a shade into the dark behind them.
		behind += vec3(0.5, 0.36, 0.8) * smoothstep(0.12, 0.0, fine) * rim * 0.45;

		// Splinters of the sky still float in the hole, each with its own piece of the evening on it.
		if (gone > 0.5) {
			vec4 splinter = pieces(at * 4.4 + vec2(TIME * 0.012, TIME * -0.007), 997.0, ignored);
			float keeps = step(0.7, scatter(splinter.xy + 3.0).y) * smoothstep(1.35, 0.7, reach);
			float inside = splinter.z - 0.13 - 0.1 * scatter(splinter.xy).x;
			behind = mix(behind, color * (0.5 + 0.5 * scatter(splinter.xy + 5.0).x), smoothstep(0.0, 0.012, inside) * keeps);
			behind += vec3(0.8, 0.7, 1.0) * smoothstep(0.022, 0.004, abs(inside - 0.008)) * keeps * 0.55;
		}

		color = mix(color, behind, gone);
		color = mix(color, vec3(0.93, 0.95, 1.0), line * (1.0 - gone) * mix(0.85, 1.0, rim));
		color = mix(color, vec3(1.0, 0.94, 1.0), smoothstep(0.022, 0.012, fine) * rim * (1.0 - gone) * 0.9);
		color += vec3(1.0, 0.82, 0.95) * exp(-fine * 34.0 / (1.0 + reach)) * front * lit * (1.0 - gone) * 0.8;
		color = mix(color, vec3(1.0, 0.95, 1.0), clamp(flash * 1.15 * exp(-reach * (0.9 + 1.4 * (1.0 - flash))), 0.0, 1.0) * step(0.05, ahead));
		color += vec3(0.5, 0.42, 0.8) * exp(-max(reach - broken, 0.0) * 2.4) * broken * (1.0 - gone) * 0.3 * step(0.05, ahead);
	}

	// The mist rises over the edge of the world, and everything below is mist.
	vec3 haze = mix(mist_color, mist_glow, pow(toward, 5.0) * 0.7);
	color = mix(color, haze, smoothstep(0.17, 0.015, height));

	// Where one looks down past the edge of the land there is a sea of clouds.
	if (height < 0.0) {
		vec2 sea = look.xz / (0.1 - height);
		float billow = texture(noise, sea * 0.09 + vec2(drift * 0.6, 0.0)).r * 0.65 + texture(noise, sea * 0.27 - vec2(drift, drift * 0.5)).r * 0.35;
		color = mix(color, mix(mix(haze, cloud_shade, 0.55), mix(haze, cloud_light, 0.5), smoothstep(0.34, 0.64, billow)), smoothstep(-0.02, -0.3, height) * 0.8);
	}

	if (drowned > 0.0 && height > 0.0) {
		color = mix(color, surface_color(look, color), drowned * smoothstep(0.06, 0.3, height));
	}

	return color;
}

void sky() {
	vec3 look = normalize(EYEDIR);
	// Once the sky is torn away nothing of it has to be worked out any more.
	vec3 color = emptiness < 0.85 ? world_color(look) : vec3(0.0);

	if (emptiness > 0.0) {
		vec3 empty = void_color(look);

		if (home_size > 0.0) {
			vec3 axis = normalize(home_way);
			vec3 side = normalize(cross(axis, vec3(0.0, 1.0, 0.0)));
			vec2 at = vec2(dot(look, side), dot(look, cross(side, axis)) * 1.7) / max(dot(look, axis), 0.08) / home_size;
			float reach = length(at) * (0.86 + 0.28 * texture(noise, at * 0.11 + TIME * 0.003).r);
			empty += vec3(0.95, 0.66, 0.36) * exp(-reach * reach * 2.6) * 0.62 + vec3(0.42, 0.3, 0.5) * exp(-reach * 1.7) * 0.34;
		}

		// The sky is not dimmed but torn open, in shreds with a glowing rim.
		vec3 share = pow(abs(look), vec3(3.0));
		share /= share.x + share.y + share.z;
		float shreds = wrapped(look, share, 0.45, vec2(0.0)) * 0.65 + wrapped(look, share, 1.4, vec2(0.2)) * 0.35;
		float through = smoothstep(0.02, 0.84, emptiness) * 1.24 - clamp((shreds - 0.22) * 1.8, 0.0, 1.0);
		color = mix(color, empty, smoothstep(0.0, 0.2, through));
		color += vec3(0.5, 0.32, 1.0) * smoothstep(-0.05, 0.04, through) * smoothstep(0.22, 0.05, through) * 0.7;
	}

	COLOR = color;
}
