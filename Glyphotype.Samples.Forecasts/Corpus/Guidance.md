# Forecasts: a grammar of text weather forecasts

## What the corpus is

Each document is one period of a seven-day point forecast ("Tonight", "Monday", "Monday Night", ...) for one place,
in the style of the US National Weather Service's text forecasts. Text is lower-cased. A document is a single line of
short sentences, each saying one thing: the sky and the temperature, the wind, a chance of precipitation, how much
might fall.

## How to approach it

- **It is templated.** Forecast text is generated from a small set of sentence frames whose slots vary: sky cover,
  high or low, a temperature, a compass direction, a speed or range of speeds, a time of day. Model the variation as
  slots and vocabularies, not as alternatives of whole sentences.
- **Prefer properties that carry meaning.** A capture should hold what a program consuming the forecast would want:
  the temperature and whether it's a high or a low, the wind's direction and speed, the chance as a number.
- **Verify wording against the corpus.** Use `search_lines` to see how a phrase is actually written before writing
  a literal.
