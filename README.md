# Congestion Tax Calculator

## Overview

This project calculates congestion tax fees for vehicles entering **Gothenburg (Sweden)** based on the **2013 rules**.  
It is built using **ASP.NET Core 8 Web API** with **Entity Framework Core** and **SQLite**.

It supports toll-free vehicles, daily maximum fees, and the single-charge rule (highest fee within 60 minutes).

---

## Features

- Calculates congestion tax per vehicle per day  
- **Daily maximum**: 60 SEK  
- **Single charge rule**: only the highest fee applies within 60 minutes  
- Supports **toll-free vehicles**:  
  `Motorbike, Emergency, Bus, Diplomat, Military, Foreign`  
- Handles **toll-free dates**: weekends, public holidays, day before holidays, and July  
- **Database seeding** for toll times, vehicles, and holidays  
- **Modular architecture**:  
  - **Core**: entities and interfaces  
  - **Application**: service logic  
  - **Infrastructure**: DbContext, seeder, repository  
  - **API**: controller endpoints
