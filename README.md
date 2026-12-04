# ExtractionThingy

## Illumination
Implementaton: Used shader graph in order to implement  
Diffuse, Ambient, & Specular were the same as shown in class  
Added the ability to toggle each property individually using the keyboard  
Added the Diffuse Wrap Shader  
<img width="852" height="207" alt="image" src="https://github.com/user-attachments/assets/81021323-4fa3-493e-ba4d-84f73ef49473" />  
This creates softer lighting by creating a smoother transition between light and shadow the adjustable values also helps me fine tune it  


## Color grading
implementation: Used shader graph and script to change it  
<img width="1187" height="466" alt="image" src="https://github.com/user-attachments/assets/3ffdf9af-2371-4fb0-bf18-ae79538a6471" />  
## Add how you got LUT here

Used the shader graph shown in the lecture slides as it wasn't covered in class, and experimented with look up tables, and tuned down the contribution of the shader graph to achieve a more natural feel.  
Created a script to swap between each look up table in order to change the look of the game

**Cool LUT**
<img width="256" height="16" alt="CoolLUT" src="https://github.com/user-attachments/assets/cc0b595b-4898-42c2-8196-edc52840f626" />  
**Warm LUT**
<img width="256" height="16" alt="WarmLUT" src="https://github.com/user-attachments/assets/709fc71d-6362-43e6-b286-650571a4c6aa" />  
**Custom LUT**
<img width="256" height="16" alt="CustomLUT" src="https://github.com/user-attachments/assets/df014c90-1a52-4110-b21d-eaa99823f0ec" />  

Used the default LUT table given in class to then put in photo shop and create a filter layer to mess with. After messing with and getting how we wanted it to look just exported it as png to implement into unity

## Shaders
**Creature shader**  
<img width="1150" height="432" alt="image" src="https://github.com/user-attachments/assets/56734e7e-b38e-4a43-ac65-da5b1710a4bb" />  
Simple Fresnel shader that outputs to emission so that there is a variable, when a creature gets hit they will flash a certain color based on the element's attack
**Portal Shader**  
<img width="905" height="465" alt="image" src="https://github.com/user-attachments/assets/6b888df4-db08-463e-b42e-5102c6b2408c" />
Shader that gets the UV and uses the twirl function in shader graph to create a twisting motion for a portal also changed it so that the portal is slightly transparent.  

**Water shader**  

<img width="324" height="174" alt="image" src="https://github.com/user-attachments/assets/d52bc1ba-c3bc-4eed-9f13-eef80d5f03d5" />  
Simple bump shader used in class with a scroll speed to be able to make it flowing. Texture found online - https://3dtextures.me/2018/11/29/water-002/

**Sand shader**

<img width="134" height="51" alt="image" src="https://github.com/user-attachments/assets/b04d2924-8fc7-4d69-9c2c-32575a4885fa" />  
Simple bump shader used in class with tiling that actually was able to be affected so the sand looked better. Texture found online - https://3dtextures.me/2018/11/29/water-002/

## Reflection
Throughout the development of Hunting Grounds, we had no real set roles. This was both a blessing and a curse, where whenever one person would start working on something 
they would have to notify the other person, so as to not step on each other's toes. This allowed us to get an understanding on how each part of the project worked. One of the most difficult 
parts of development was time management. Over the past few months, a lot of our time was spent on other projects, and assignments, leaving little time each week for Hunting Grounds. 
When attempting to create the bump shader in the shader graph it didn't work properly and we were unhappy with the outcome. We switched over to using shaderlab. One of the issues was 
trying to figure out color grading, since color grading was such a new topic, and it was just skimmed over in class, we struggled to obtain a deeper understanding of it. It took us a while 
but eventually we figured it out. Since our proposal was just a framework, we didn’t need to cut out any particular part of the proposal. Overall, this part of the development process has helped 
us figure out the scope of the final project for this assignment.

## Unlisted video
https://youtu.be/kNI-LwwLT5k 


## Final Course Project

## Shaders

**Sky**


<img width="491" height="277" alt="image" src="https://github.com/user-attachments/assets/47d339dd-65e8-4e76-a18e-d267f2965e5c" />



<img width="233" height="194" alt="image" src="https://github.com/user-attachments/assets/b778e916-f128-4d73-a860-6983366450dd" />


The sky shader is just a basic scrolling texture that takes time and multiplies it by x and y, then add it into tiling and offset node into the sample texture that goes into the base color of the fragment shader. This allows the sky to be offset by whatever value chosen as well as multiplied by time to ensure that it moves. This creates the illusion of a moving sky instead of a still and boring sky that doesn't make sense.

**Swamp**


<img width="476" height="359" alt="image" src="https://github.com/user-attachments/assets/c4e5bd88-ad09-4e23-9934-fed5e45c7dfd" />



<img width="470" height="366" alt="image" src="https://github.com/user-attachments/assets/1e007fca-a39d-471b-b4d8-047f071e88e7" />



The swamp shader is also another scrolling texture that allows it to make the illusion of the swamp not look like still water because swamp water has a little movement to it. For this we multiplied scroll speed by time and plugged it into a tiling and offset node which went into the sample texture and being dragged into the base color. The other part was using the position in the vertex part because that is what allowed us to create the height map so there is texture to it and not it looking all flat. This was achieved by taking our height map texture and multiplying it by a float which multiplies by a normal vector. After that we added that value to the position node and plugged it into vertex part.

**Ripple effect**


<img width="507" height="181" alt="image" src="https://github.com/user-attachments/assets/cd023caf-6b5e-443f-ab40-c25cf246580d" />



<img width="668" height="282" alt="image" src="https://github.com/user-attachments/assets/ef474acc-a15f-4ce3-a4d8-955f37934e26" />



The ripple effect shader is a bit more complicated as it uses 2 particle systems as well. One particle system is used to create the rain effect that collides with the ground and when it collides there is the sub emitter particle of the ripple effect that spawns in. The shader itself is composed of time being multiplied by a speed float to create how fast the ripples should actually be. This is being multiplied by our uv that goes into a length node. These 2 things go into a subtract node which goes into a sine node to create the actual ripple effect. Then we have the texture which is just a ring is being multiplied by the ripple height which then multiplies by a normal vector. After it gets added to a position node and then gets plugged into the vertex part to create the effect of it.

**Grass**


<img width="623" height="499" alt="image" src="https://github.com/user-attachments/assets/e05d83ff-5289-4a4a-9484-7c31e90b250a" />



<img width="689" height="385" alt="image" src="https://github.com/user-attachments/assets/d18cefca-1678-455d-a292-390b7988bed6" />



The grass shader is using time multiplied by wind speed which goes into a tiling and offset node with position to get the position of the grass and makes it move. It then goes into a gradient noise that has a scale of the wind size float which is being multiplied by the wind intensity. After that we take the position and saturate it to get only the vales above 0 and multiply that by the gradient noise to where it clamps the grass to the ground. We take the top and bottom color and lerp it with vertex colors. Then we put the sample texture iit gnto the alpha of the fragment shader because if not it is just 2 planes and it would not be using the alpha clipping that was created for the grass.

**Glass**
<img width="432" height="385" alt="image" src="https://github.com/user-attachments/assets/39f78d8c-aa7e-4d5b-ab36-05c392d53485" />



<img width="1031" height="717" alt="image" src="https://github.com/user-attachments/assets/af71bf4b-7e52-4e42-87d1-38fe30361339" />

glass effect shader is using a fresnel effect which is then multiplied by the normal vector, and negated to get the right direction. Then multiply it by a float called refraction strength, and then multiplied by   screen position, then it is added to help get the outer rim effect of the glass. On the bottom branch it is just the fresnel effect added with a base amount for the opacity and then saturated and outputed to   the alpha layer.
 
**Lava**

<img width="997" height="632" alt="image" src="https://github.com/user-attachments/assets/e2b8e6e9-d8cc-441e-8da2-fdc5cbb1eaa3" />

The lava shader is a type of scrolling shader, it starts off as a scrolling shader, which takes the X/Y components and adds it to the uv. then I used a gradient noise to get random patterns, then use smoothstep to bring out the black sections more without making it completely black, then multiplied it by a texture and colored it then put it with the emissions channel. 

## Reflection
Through the continued development of Hunting Grounds, we had more experience and our tasks became clearer over time. Throughout the creation of this project, we had   
some struggles, with the main one being scope creep. We initially had the plan to make 3 distinct areas, The base, The Zone, and The Battle, the base would be where you would upgrade   
and unlock various different creatures, however this became a struggle especially as we added more and more creatures. We eventually decided that this was not going to work and decided to  
scrap the idea to make it more manageable. While our shader skills were improving, we noticed that the base shaders did not align with how we wanted our game to look, so we experimented with various different   effects to achieve the look we were going for. Overall, this project helped us work with shaders more, and has taught us about how we should approach projects in the future.
## Unlisted Video
https://youtu.be/u82wSYV58cQ

