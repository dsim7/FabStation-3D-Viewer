# FabStation 3D Viewer README

## 1. Project Setup

Unity version: 2022.3.32f1 LTS  
Scene: Assets/Scenes/MainScene.unity

## 2. Code Organization

The project is organized by features. The Interactions folder has subfolders for the different features implemented in the project, including Input, the Measure Tool, Tool Navigation UI, and Viewer Navigation UI.

Within each feature folder, assets are separated by type, keeping scripts, prefabs, materials, and other related assets together. I find that keeping assets associated with a particular feature together makes the project easier to navigate and maintain. It also makes features more self-contained, so developers can understand or modify one area without needing to search across several unrelated folders. While this is my preferred method of project organization, I recognize the importance of established team conventions and am flexible about adapting to an existing organizational structure.

I separated Input into its own feature to create an abstraction layer that supports other platforms. I know FabStation works with AR and other platforms besides desktop, so this abstraction layer greatly simplifies any future attempts to extend this application to other input methods, such as mobile or XR headsets. The InputSource abstraction translates platform-specific input into common interaction events, which are consumed by the other interaction mechanics.

## 3. Implementation Approaches

### Automatic Pivot

The model is parented to a pivot transform, which determines the point around which the model rotates.

When the user pans, the pivot and camera move together, while the model is repositioned locally to compensate for the pivot's movement. This keeps the model stationary on screen while changing the point around which it rotates.

One limitation is that the pivot does not automatically update based on what part of the model becomes prominent during rotation, as opposed to panning. For example, if the user rotates the beam to bring one end closer to the camera, the pivot remains at its original position. Further rotation may cause the area of interest to move out of view. If the desired behaviour is for the pivot to also update after a rotation, this could be implemented using a raycast from the centre of the screen onto the model after finishing a rotation. However, this could also produce undesirable behaviour in some situations. For example, when viewing a spherical model, it may be preferable to keep the pivot at its centre so the model can be rotated uniformly, similar to a globe.

### Snapping

Snapping is implemented in two stages.

Firstly, the MeshFeatureExtractor processes the mesh vertices and triangles to identify sharp edges and candidate corners.

I calculate the normal of each triangle and associate that normal with each of its three edges. This allows me to identify the adjacent triangle normals for each unique edge. By comparing an edge's adjacent normals, I can determine whether the edge is a sharp edge. Boundary edges are also considered sharp edges.

The MeshFeatureDebugDrawer draws lines for these feature edges in the Scene view, allowing me to visually ensure the correct edges are identified.

Corners are identified by counting how many sharp edges connect to a vertex. If a vertex is used in two or more sharp edges, it is considered a corner.

With this algorithm, there is an edge case that is not yet accounted for: if a straight edge on the mesh is broken into two sharp edge segments, the centre vertex would be considered a corner even though it lies along a straight edge. This could be refined by comparing the directions of the sharp edges. If they form an approximately straight continuation, the vertex may be part of a segmented straight edge and should be discounted as a corner.

Next, the SnapResolver takes the extracted features and determines whether the current cursor location is near a sharp edge or corner, returning a snapping point. I convert between local, world, and screen space to ensure that "closest to the cursor" is determined correctly. I use vector projection to determine the closest point along an edge between two vertices, while accounting for camera depth.

I also account for occlusion to avoid snapping to features hidden behind visible geometry. To do this, a raycast is performed toward the candidate location. If the distance between the raycast hit and the candidate is less than a threshold, the candidate is discarded.

The SnapResolver may also potentially have performance issues because every edge is evaluated for snapping during each drag over the model. On large, complicated, or highly detailed meshes, this may slow the application down. Performance could be improved with a feature such as spatial filtering.

## 4. Unfinished Work

- The preset views in the header (Top, Side, Diagonal) are not implemented.
- Corner detection is approximate and can incorrectly classify vertices along segments of straight edges.

## 5. AI Tools

I used ChatGPT to discuss implementation strategies and algorithms, as well as to generate code for some of those implementations. I reviewed and adapted the code for correctness and architecture, and used the process as an opportunity to learn about areas I was less familiar with.

The mesh feature extraction and snapping systems were particularly useful learning experiences. I used AI to explore different approaches, then worked through the underlying algorithms to understand how Unity stores mesh data and how to identify geometric features. I also used AI to help develop the input abstraction layer, which was an architectural decision I wanted to incorporate into the project from the beginning.