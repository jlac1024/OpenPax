#!/usr/bin/env bash
# Prints the GitHub runner to build Linux on: ubuntu-22.04 while GitHub
# still offers it, as building on the oldest Ubuntu lets the bundle start on
# the most systems (it links against that release's glibc); ubuntu-latest
# once GitHub has retired it, so a retired image never stops a build.
# GitHub's list of hosted images (actions/runner-images) drops an image when
# it is retired. If the list cannot be read, 22.04 is kept: during its
# retirement a failed run is run again (retry.yml), and the next one asks again.
#   tools/linux_runner.sh   (in a workflow: echo "runner=$(...)" >> "$GITHUB_OUTPUT")
set -uo pipefail

PREFERRED="ubuntu-22.04"
FALLBACK="ubuntu-latest"
LIST="https://raw.githubusercontent.com/actions/runner-images/main/README.md"

if ! images="$(curl -fsSL --retry 3 --max-time 30 "$LIST")"; then
  echo "linux_runner.sh: GitHub's image list could not be read; keeping $PREFERRED" >&2
  echo "$PREFERRED"
elif grep -qF "\`$PREFERRED\`" <<< "$images"; then
  echo "$PREFERRED"
else
  echo "linux_runner.sh: GitHub no longer lists $PREFERRED; building on $FALLBACK" >&2
  echo "$FALLBACK"
fi
