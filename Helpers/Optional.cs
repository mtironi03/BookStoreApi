#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BookStoreApi.Helpers
{
    /// <summary>
    /// Struttura (struct) immutabile che incapsula un valore generico, permettendo di distinguere 
    /// in modo inequivocabile tra un campo omesso nel payload JSON e un campo esplicitamente valorizzato.
    /// Viene decorata con l'attributo JsonConverter per delegare la serializzazione alla factory custom.
    /// </summary>
    [JsonConverter(typeof(OptionalConverterFactory))]
    public readonly struct Optional<T>
    {
        private readonly T? _value;

        /// <summary>
        /// Flag booleano che indica se la proprietà ha ricevuto un valore (incluso il valore 'null') 
        /// in fase di deserializzazione.
        /// </summary>
        public bool HasValue { get; }

        /// <summary>
        /// Restituisce il valore incapsulato. 
        /// Lancia un'eccezione se si tenta di accedere al valore quando <see cref="HasValue"/> è false,
        /// forzando uno stile di programmazione difensivo.
        /// </summary>
        public T? Value
        {
            get
            {
                if (!HasValue)
                {
                    throw new InvalidOperationException(
                        "L'oggetto Optional non contiene alcun valore.");
                }

                return _value;
            }
        }

        /// <summary>
        /// Costruttore che inizializza l'oggetto Optional impostando HasValue a true.
        /// </summary>
        public Optional(T? value)
        {
            HasValue = true;
            _value = value;
        }

        /// <summary>
        /// Restituisce un'istanza vuota di Optional, che rappresenta lo stato "non impostato" (undefined).
        /// </summary>
        public static Optional<T> None => default;

        /// <summary>
        /// Operatore di conversione implicita per semplificare l'assegnazione diretta di un valore T 
        /// a una proprietà di tipo Optional&lt;T&gt;.
        /// </summary>
        public static implicit operator Optional<T>(T? value)
            => new(value);

        public override string ToString()
        {
            if (!HasValue)
                return "<unset>";

            return _value?.ToString() ?? "<null>";
        }
    }

    /// <summary>
    /// Factory per la creazione dinamica del convertitore JSON appropriato.
    /// Intercetta i tipi Optional&lt;T&gt; a runtime e istanzia il convertitore generico specifico.
    /// </summary>
    public sealed class OptionalConverterFactory : JsonConverterFactory
    {
        public override bool CanConvert(Type typeToConvert)
        {
            return typeToConvert.IsGenericType &&
                   typeToConvert.GetGenericTypeDefinition() == typeof(Optional<>);
        }

        public override JsonConverter CreateConverter(
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            var valueType = typeToConvert.GetGenericArguments()[0];

            var converterType =
                typeof(OptionalConverter<>).MakeGenericType(valueType);

            return (JsonConverter)Activator.CreateInstance(converterType)!;
        }
    }

    /// <summary>
    /// Convertitore JSON personalizzato che implementa l'effettiva logica di lettura (deserializzazione) 
    /// e scrittura (serializzazione) per il tipo <see cref="Optional{T}"/>.
    /// </summary>
    public sealed class OptionalConverter<T> : JsonConverter<Optional<T>>
    {
        // Verifica pre-calcolata per capire se il tipo T è un Value Type non nullable (es. int, non int?)
        private static readonly bool IsNonNullableValueType =
            typeof(T).IsValueType &&
            Nullable.GetUnderlyingType(typeof(T)) is null;

        public override Optional<T> Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            // Se il client ha inviato esplicitamente "null" nel JSON
            if (reader.TokenType == JsonTokenType.Null)
            {
                // Controllo difensivo: impedisce di assegnare null a tipi primitivi non nullable (es. un 'int')
                if (IsNonNullableValueType)
                {
                    throw new JsonException(
                        $"Impossibile assegnare null al tipo non nullable '{typeof(T).Name}'. " +
                        $"Utilizzare Optional<{typeof(T).Name}?> se il dominio ammette valori null.");
                }

                return new Optional<T>(default);
            }

            // Altrimenti delega la deserializzazione del valore al motore standard di System.Text.Json
            var value = JsonSerializer.Deserialize<T>(
                ref reader,
                options);

            return new Optional<T>(value);
        }

        public override void Write(
            Utf8JsonWriter writer,
            Optional<T> value,
            JsonSerializerOptions options)
        {
            // Se il campo non ha valore (omesso), scrive semplicemente null nel JSON in uscita
            // (Sebbene di solito i campi non valorizzati vengano del tutto ignorati dal serializer grazie a JsonIgnoreCondition)
            if (!value.HasValue)
            {
                writer.WriteNullValue();
                return;
            }

            JsonSerializer.Serialize(
                writer,
                value.Value,
                options);
        }
    }
}