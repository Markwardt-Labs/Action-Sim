// What stands many times over is drawn finer near the eye than far from it. Each one goes over from one version to the next by itself, in fine dots: where the one leaves off the other begins, so nothing pops and nothing shows through.
uniform vec3 viewer;
// How much further than usual the player wants to see what is fine.
global uniform float scenery_reach;
// From how far away it is seen, how far, and over how many meters it comes and goes. Nothing at all means always.
instance uniform vec3 span = vec3(0.0);

// How much of one that stands somewhere is there: what has come, and what has not gone yet.
vec2 spanned(vec3 origin) {
	float away = distance(origin, viewer);
	vec3 seen = span * scenery_reach;
	return vec2(seen.x > 0.0 ? smoothstep(seen.x - seen.z, seen.x, away) : 1.0, seen.y > 0.0 ? 1.0 - smoothstep(seen.y - seen.z, seen.y, away) : 1.0);
}

bool absent(vec2 there, vec2 pixel) {
	float dots = fract(52.9829189 * fract(dot(floor(pixel), vec2(0.06711056, 0.00583715))));
	return dots > there.y || dots < 1.0 - there.x;
}
