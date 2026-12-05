# Release Gates

## Candidate evidence

- target commit and semantic version
- pinned Godot version and export template version
- compile, rule, integration, replay, UI, and simulation results
- content and asset manifest validation
- exported binary smoke result
- platform architecture and signing or trust status
- artifact byte size and SHA-256
- save compatibility and migration policy
- known issues and provisional content
- human test cohort and unresolved severity counts

Cross-exporting a Windows executable on macOS does not count as Windows runtime verification. An unsigned macOS build may be suitable for an internal prerelease only when the download instructions and Gatekeeper limitations are explicit.

Keep prior prereleases intact. Publish a new tag for behavior changes and attach artifacts built from that tag or commit.
