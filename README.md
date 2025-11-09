# NotNImpeller

NotNImpeller is a C# binding for [Impeller](https://github.com/flutter/engine/blob/main/impeller/README.md), and a alternative take to [NImpeller](https://github.com/avaloniaui/nimpeller) to see if this way could work better. This repo is experimental so I can try things without making a big PR straight into NImpeller. 

I took ideas from other binding projects I've done, like [DA.Whisper](https://github.com/drasticactions/da.whisper) for this.

# Binding

I used [csbindgen](https://github.com/Cysharp/csbindgen) and [bindgen](https://github.com/rust-lang/rust-bindgen) to bind Impeller's headers from C to Rust to C# for its native interop. This can be invoked from the make command `make binding`. You need a modern rust/cargo install for it to work. As part of the generation, it automatically adds the comments from the Impeller headers to the NativeMethods file. 

This should be _much_ easier to run long term.

# Native Libaries

Use the make command `make native-sdk` to download the native libraries from the Impeller CI to fill out the runtime folder. This will need to be updated to support more platforms.



