using System;
using System.Collections.Generic;
using System.Linq;

namespace PokemonBattleSimulator;

/// <summary>
/// Director that orchestrates PokemonTeam creation through a provided builder.
/// </summary>
internal sealed class PokemonTeamDirector
{
    /// <summary>
    /// Builds a team from the provided list of Pokemon.
    /// </summary>
    /// <param name="builder">Builder used to create the team.</param>
    /// <param name="teamName">Name of the team.</param>
    /// <param name="pokemon">Pokemon to add to the team in order.</param>
    /// <returns>Built PokemonTeam.</returns>
    /// <exception cref="ArgumentNullException">Builder or Pokemon list is null.</exception>
    public PokemonTeam BuildTeam(PokemonTeamBuilder builder, string teamName, IEnumerable<Pokemon> pokemon)
    {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        if (pokemon == null) throw new ArgumentNullException(nameof(pokemon));

        builder.Reset().WithName(teamName);

        foreach (var p in pokemon)
        {
            builder.AddPokemon(p);
        }

        return builder.Build();
    }

    /// <summary>
    /// Builds a full-size team by repeatedly cycling through provided Pokemon.
    /// </summary>
    /// <param name="builder">Builder used to create the team.</param>
    /// <param name="teamName">Name of the team.</param>
    /// <param name="repeatingPokemon">Pokemon pattern to repeat.</param>
    /// <returns>Built PokemonTeam containing exactly MaxTeamSize Pokemon.</returns>
    /// <exception cref="ArgumentNullException">Builder, repeating Pokemon list or any Pokemon in the pattern is null.</exception>
    /// <exception cref="ArgumentException">No repeating Pokemon provided.</exception>
    public PokemonTeam BuildRepeatedTeam(PokemonTeamBuilder builder, string teamName, params Pokemon[] repeatingPokemon)
    {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        if (repeatingPokemon == null) throw new ArgumentNullException(nameof(repeatingPokemon));
        if (repeatingPokemon.Length == 0)
        {
            throw new ArgumentException("At least one Pokemon must be provided.", nameof(repeatingPokemon));
        }
        if (repeatingPokemon.Any(p => p == null))
        {
            throw new ArgumentNullException(nameof(repeatingPokemon), "Pokemon pattern cannot contain null values.");
        }

        builder.Reset().WithName(teamName);

        for (int i = 0; i < PokemonTeam.MaxTeamSize; i++)
        {
            builder.AddPokemon(repeatingPokemon[i % repeatingPokemon.Length]);
        }

        return builder.Build();
    }
}