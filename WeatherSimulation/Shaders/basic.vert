#version 330 core

layout(location = 0) in vec2 aPosition;
layout(location = 1) in vec4 aColor;

uniform mat4 uModel = mat4(1.0);      // per-object transform
uniform mat4 uWorld = mat4(1.0);      // whole-scene transform (water reflection)
uniform mat4 uProjection = mat4(1.0); // keeps the aspect ratio correct
uniform vec4 uTint = vec4(1.0);       // per-object color and opacity multiplier
uniform vec3 uLight = vec3(1.0);      // ambient light (weather and time of day)
uniform float uPointSize = 2.0;       // size of GL_POINTS in pixels

out vec4 vColor;

void main()
{
    vColor = vec4(aColor.rgb * uTint.rgb * uLight, aColor.a * uTint.a);
    gl_Position = uProjection * uWorld * uModel * vec4(aPosition, 0.0, 1.0);
    gl_PointSize = uPointSize;
}