# MIC Green AR — Real Space Studio

MIC Green AR is a browser based, camera-first sustainability object placement experience. The application uses Three.js, procedural low-poly geometry and WebXR hit testing; it has no build step and no API keys.

## Run

Serve this folder over HTTPS (or `localhost`) and open `index.html` in a recent browser. Camera and immersive AR permissions require a secure origin. Android Chrome and other WebXR browsers may support `immersive-ar` and hit testing when the device has compatible AR services. The app checks support when the visitor starts AR and relies on the browser's native AR permission prompt.

If WebXR is unavailable or the device does not support immersive AR, the app stays in an explicitly labelled interactive 3D preview. That preview supports model placement and editing but does not use the device camera or world tracking. iOS Safari generally needs a compatible native/WebAR route for tracked AR; this project currently offers the honest 3D preview fallback instead of claiming that camera overlay is world tracked.

## Controls

1. Select an object in the bottom library. The selection shows an actual Three.js geometry preview.
2. Choose **Add to scene**. In immersive AR, move the device until the green reticle appears on a detected surface, then tap to anchor the object. In preview, tap the viewing area to place it.
3. Select objects to edit. Use the move, rotate, resize, duplicate and delete controls. Placed objects retain separate transforms and identity.

The library includes lighting, fan, solar, waste, plant, vertical garden and water collection models made from Three.js geometry and materials. They are educational, low-poly models, not downloaded GLB assets or manufacturer product models.

## Current limitations

- No automated environment/object detection is implemented. No detections or AI recommendations are presented as real.
- Surface placement requires a compatible immersive WebXR browser and device with hit-test support. iOS/browser and desktop users receive an interactive 3D preview.
- The Three.js modules load from jsDelivr; an internet connection is required. If loading fails, the page shows an initialization error.
- Validate the experience on the actual HTTPS exhibition devices. Camera access and AR tracking could not be confirmed without access to those devices.
