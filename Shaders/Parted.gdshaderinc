// Where the eye is, and what it is on with the width of it, or no width at all.
global uniform vec3 eye_place;
global uniform vec4 eye_goal;

// Whether a point stands between the eye and what it is on, where things part like a curtain of fine dots. Leaves have to give more room than walls, which is the last number.
bool parted(vec3 world, vec2 pixel, float room) {
	if (eye_goal.w <= 0.0) {
		return false;
	}

	vec3 line = eye_goal.xyz - eye_place;
	float far = max(length(line), 0.01);
	vec3 way = line / far;
	vec3 to = world - eye_place;
	float share = dot(to, way) / far;
	float off = length(to - way * dot(to, way));
	float wide = mix(0.4, eye_goal.w, clamp(share, 0.0, 1.0)) + room;
	float gone = smoothstep(wide, wide * 0.55, off) * smoothstep(0.97, 0.84, share) * step(0.0, share);
	gone = max(gone, smoothstep(0.9 + room, 0.35 + room * 0.8, length(to)));
	return gone > fract(52.9829189 * fract(dot(floor(pixel), vec2(0.06711056, 0.00583715)))) + 0.02;
}
