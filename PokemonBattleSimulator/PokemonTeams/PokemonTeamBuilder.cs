using System;
using System.Collections.Generic;

namespace PokemonBattleSimulator;

/// <summary>
/// Fluent builder for creating Pokemon teams in a step-by-step way.
/// </summary>
internal sealed class PokemonTeamBuilder
{
    private string? _name;
    private readonly List<Pokemon> _pokemon = new();

    /// <summary>
    /// Clears builder state so the same builder instance can be reused safely.
    /// </summary>
    /// <returns>The current builder instance.</returns>
    public PokemonTeamBuilder Reset()
    {
        _name = null;
        _pokemon.Clear();
        return this;
    }

    /// <summary>
    /// Sets the team name.
    /// </summary>
    /// <param name="name">Name of the team.</param>
    /// <returns>The current builder instance.</returns>
    /// <exception cref="ArgumentNullException">Team name is null or empty.</exception>
    public PokemonTeamBuilder WithName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Team name cannot be empty.", nameof(name));
        }

        _name = name;
        return this;
    }

    /// <summary>
    /// Adds a Pokemon to the team in the next available slot.
    /// </summary>
    /// <param name="pokemon">Pokemon to add.</param>
    /// <returns>The current builder instance.</returns>
    /// <exception cref="ArgumentNullException">Pokemon is null.</exception>
    /// <exception cref="InvalidOperationException">Team already has the maximum number of Pokemon.</exception>
    public PokemonTeamBuilder AddPokemon(Pokemon pokemon)
    {
        if (pokemon == null)
        {
            throw new ArgumentNullException(nameof(pokemon), "Pokemon cannot be null.");
        }

        if (_pokemon.Count >= PokemonTeam.MaxTeamSize)
        {
            throw new InvalidOperationException($"A team can contain at most {PokemonTeam.MaxTeamSize} Pokemon.");
        }

        _pokemon.Add(pokemon);
        return this;
    }

    /// <summary>
    /// Builds a Pokemon team from the collected values.
    /// </summary>
    /// <returns>A new PokemonTeam instance.</returns>
    /// <exception cref="InvalidOperationException">Team name is not set or no Pokemon have been added.</exception>
    public PokemonTeam Build()
    {
        if (string.IsNullOrWhiteSpace(_name))
        {
            throw new InvalidOperationException("Team name must be set before building.");
        }

        if (_pokemon.Count == 0)
        {
            throw new InvalidOperationException("A team must contain at least one Pokemon.");
        }

        var team = new PokemonTeam(_name, _pokemon[0]);
        for (int i = 1; i < _pokemon.Count; i++)
        {
            team.AddPokemon(i, _pokemon[i]);
        }

        return team;
    }
}