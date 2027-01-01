#version 450
// Luxgraph VGA CRT. One pass, soft beam, faint phosphor stripes.
#pragma parameter SCREEN_SCALE "Screen scale" 1.0 0.6 1.0 0.01
layout(push_constant) uniform Settings { float SCREEN_SCALE; } crt;
layout(std140,set=0,binding=0) uniform UBO {
 mat4 MVP;
 vec4 OutputSize;
 vec4 SourceSize;
} u;
#pragma stage vertex
layout(location=0) in vec4 Position;
layout(location=1) in vec2 TexCoord;
layout(location=0) out vec2 uv;
void main(){
 gl_Position=u.MVP*Position;
 uv=TexCoord;
}
#pragma stage fragment
layout(location=0) in vec2 uv;
layout(location=0) out vec4 color;
layout(set=0,binding=2) uniform sampler2D Source;
void main(){
 vec2 pos=(uv-0.5)/crt.SCREEN_SCALE;
 if(max(abs(pos.x),abs(pos.y))>0.5){color=vec4(0.,0.,0.,1.);return;}
 vec2 texel=u.SourceSize.zw;
 vec2 p=clamp(pos+0.5,texel*0.5,1.0-texel*0.5);
 vec2 grid=p*u.SourceSize.xy;
 vec2 delta=fract(grid)-0.5;
 vec2 sharp=grid-delta+mix(delta,4.0*delta*delta*delta,vec2(0.26,0.50));
 vec2 q=sharp*texel;
 vec3 c=texture(Source,q).rgb;
 vec2 dx=vec2(texel.x*0.66,0.);
 c=mix(c,0.5*(texture(Source,clamp(q-dx,texel*0.5,1.0-texel*0.5)).rgb+texture(Source,clamp(q+dx,texel*0.5,1.0-texel*0.5)).rgb),0.17);
 float rows=u.SourceSize.y*(u.SourceSize.y<300.0?2.0:1.0);
 float beam=smoothstep(1.6,2.7,u.OutputSize.y*crt.SCREEN_SCALE/rows);
 float scan=1.0-0.085*beam*cos(6.2831853*p.y*rows);
 vec3 mask=1.0+0.038*cos(2.0943951*(floor(gl_FragCoord.x)+vec3(0.,1.,2.)));
 float falloff=1.0-0.085*dot(pos,pos);
 color=vec4(c*scan*mask*falloff*1.022,1.);
}
