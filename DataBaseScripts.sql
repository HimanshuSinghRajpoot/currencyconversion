CREATE TABLE Currency (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Code TEXT NOT NULL,
    Description TEXT NOT NULL
);
CREATE TABLE referencecurrency (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Type TEXT NOT NULL,
    Author TEXT NOT NULL,
    RefCurrency TEXT NOT NULL,
    RefAmount numeric(22,7) NOT NULL
);
CREATE  TABLE exchangeRate (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CurrencyId TEXT NOT NULL,
    Rate numeric(22,7) NOT NULL,
    referencecurrencyid INTEGER NOT NULL,
    CreatedAt TEXT NOT NULL,
    UpdatedAt TEXT NOT NULL,
    FOREIGN KEY (referencecurrencyid) REFERENCES referencecurrency(Id),
    FOREIGN KEY (CurrencyId) REFERENCES Currency(Id)
);

CREATE TABLE CurrencyConversions (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    SourceCurrency INTEGER NOT NULL,     -- USD
    TargetCurrency INTEGER NOT NULL,     -- DKK
    SourceAmount numeric(22,7) NOT NULL,       -- 150
    ConvertedAmount numeric(22,7) NOT NULL,    -- 969.00 (example)
    ExchangeRateUsed numeric(22,7) NOT NULL,
    ExchangeRateDate TEXT NOT NULL,
    CreatedAt TEXT NOT NULL,
    FOREIGN KEY (SourceCurrency) REFERENCES Currency(Id),
    FOREIGN KEY (TargetCurrency) REFERENCES Currency(Id)
);