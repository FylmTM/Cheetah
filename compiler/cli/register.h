#pragma once

#include <stdbool.h>

#include "build.h"

// `purr register <built folder | build ID> --project <key> [options]`: tells purrnet.dev about a build, so Consensus
// rooms run it, and sends it the file its matches are watched with.
// The one place that does, for every engine. argv is the command line as main has it, `register` at argv[1]. 0 with
// nothing said once it's registered; 1 with one line on stdout, `<word>: <sentence>`, the word one of a fixed list, or
// with --messages json one error whose code is that word, by which the engines tell them apart; 2 for a command line that can't be right.
int purr_register(int argc, char **argv);

// `purr unity` and `purr web` with --project: the build they made is registered and its file sent, by purr_register with
// what the build was given. `fed` is --token-stdin. purr_register_can is asked before the build: false once it has said
// what is missing, the project's key or a token.
bool purr_register_can(const char *project, bool fed);
int purr_register_built(const build_options *opts, const char *project, bool fed);

// Takes the publisher token out of this process's environment, so nothing purr starts has it: called first, whatever
// the command. Only purr_register reads what it took.
void purr_register_take_token(void);
