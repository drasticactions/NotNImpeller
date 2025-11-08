fn main() {
    bindgen::Builder::default()
        .header("../../impeller_sdk/linux-x64/include/impeller.h") // assuming the API is the same
        .clang_arg("-I../../impeller_sdk/linux-x64/include")
        .allowlist_function("Impeller.*")
        .allowlist_function("impeller_.*")
        .allowlist_type("Impeller.*")
        .allowlist_var("IMPELLER_.*")
        .use_core()
        .parse_callbacks(Box::new(bindgen::CargoCallbacks::new()))
        .generate().unwrap()
        .write_to_file("bindings.rs").unwrap();

    csbindgen::Builder::default()
        .input_bindgen_file("bindings.rs")
        .rust_file_header("use super::impeller::*;")
        .csharp_dll_name("impeller")
        .csharp_namespace("Impeller.Internal")
        .csharp_class_accessibility("internal")
        .csharp_dll_name_if("IOS || MACOS || TVOS || MACCATALYST", "__Internal")
        .generate_to_file("impeller_ffi.rs", "../../src/NImpeller/NativeMethods.g.cs")
        .unwrap();
}