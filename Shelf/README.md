# Shelf

Pack modules boxed up and kept out of the build. Nothing here compiles: no project includes this folder.
To bring one back, `git mv` its folder into `BossMod.WIPNonu` (or `BossMod.Nonu`) under its original path and build.

## DunScaith (shelved 2026-12-05)

Our A31-A36 (BMR ports, refreshed 2026-12-03 by `tools\bmrport.py --fix`), from
`BossMod.WIPNonu/Heavensward/Alliance/`. Shelved because xan's stock A31-A35 shipped in store 7.5.8.17 and take over
the same encounters (A34 and A35 were stubs when shelved). xan's A35 also lists Diabolos Hollow (0x1908) as `BossP2`,
so our A36 went too. Useful later to offer pieces to xan, or to compare once xan's versions fill in.

## VoidArk and WeepingCity (shelved 2026-12-08)

Our A11-A14 (Void Ark) and A21-A25 (Weeping City), BMR ports refreshed 2026-12-03, from
`BossMod.WIPNonu/Heavensward/Alliance/`. Shelved because xan's stock A11-A14 and A21-A25 landed on upstream testing
(`31559d39b`, `0115453e8`) and take over the same encounters (two modules per primary OID otherwise). Nonu chose to shelve
before they reach a store release, so the store BossMod has no Void Ark or Weeping City module until the next one
after 7.5.8.21. Our A12 was named A12IrminsulSawtooth; stock calls it A12Sawtooth.
