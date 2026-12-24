// GaiaPressShared/Services/DataBaseWriteService.cs
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using GaiaPressShared.Models;

namespace GaiaPressShared.Services
{
    public class DatabaseWriteService
    {
        private readonly string _connectionString;

        public DatabaseWriteService()
        {
            _connectionString = DatabaseConnection.ConnectionString;
        }

        /// <summary>
        /// Insère une ligne dans une table (générique)
        /// </summary>
        public bool InsertRow(string tableName, Dictionary<string, object> values)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var columns = string.Join(", ", values.Keys);
                    var parameters = string.Join(", ", values.Keys.Select(k => "@" + k));

                    var query = $"INSERT INTO [{tableName}] ({columns}) VALUES ({parameters})";
                    var command = new SqlCommand(query, connection);

                    foreach (var kvp in values)
                    {
                        command.Parameters.AddWithValue("@" + kvp.Key, kvp.Value ?? DBNull.Value);
                    }

                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur insertion {tableName} : {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Met à jour une ligne dans une table (clé String)
        /// </summary>
        public bool UpdateRowByRef(string tableName, string idColumnName, string id,
                                   Dictionary<string, object> values)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var setClause = string.Join(", ", values.Keys.Select(k => $"[{k}] = @{k}"));

                    var query = $"UPDATE [{tableName}] SET {setClause} WHERE [{idColumnName}] = @ID";
                    var command = new SqlCommand(query, connection);

                    foreach (var kvp in values)
                    {
                        command.Parameters.AddWithValue("@" + kvp.Key, kvp.Value ?? DBNull.Value);
                    }
                    command.Parameters.AddWithValue("@ID", id);

                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur mise à jour {tableName} : {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Met à jour une ligne dans une table (clé Integer)
        /// </summary>
        public bool UpdateRow(string tableName, string idColumnName, int id,
                              Dictionary<string, object> values)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var setClause = string.Join(", ", values.Keys.Select(k => $"[{k}] = @{k}"));

                    var query = $"UPDATE [{tableName}] SET {setClause} WHERE [{idColumnName}] = @ID";
                    var command = new SqlCommand(query, connection);

                    foreach (var kvp in values)
                    {
                        command.Parameters.AddWithValue("@" + kvp.Key, kvp.Value ?? DBNull.Value);
                    }
                    command.Parameters.AddWithValue("@ID", id);

                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur mise à jour {tableName} : {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Supprime une ligne d'une table (clé String)
        /// </summary>
        public bool DeleteRowByRef(string tableName, string idColumnName, string id)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = $"DELETE FROM [{tableName}] WHERE [{idColumnName}] = @ID";
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ID", id);

                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur suppression {tableName} : {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Supprime une ligne d'une table (clé Integer)
        /// </summary>
        public bool DeleteRow(string tableName, string idColumnName, int id)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = $"DELETE FROM [{tableName}] WHERE [{idColumnName}] = @ID";
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ID", id);

                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur suppression {tableName} : {ex.Message}");
                return false;
            }
        }

        // ============================================
        // MÉTHODES SPÉCIFIQUES - Chantier
        // ============================================

        public bool InsertChantier(string RefChantier, string NomChantier, string DescriptifChantier,
                                   string RefClient, string Entreprise, string Adresse,
                                   string Telephone, string Reference)
        {
            var values = new Dictionary<string, object>
            {
                {"RefChantier", RefChantier},
                {"NomChantier", NomChantier},
                {"DescriptifChantier", DescriptifChantier},
                {"RefClient", RefClient},
                {"Entreprise", Entreprise},
                {"Adresse", Adresse},
                {"Telephone", Telephone},
                {"Reference", Reference}
            };
            return InsertRow("Chantier", values);
        }

        public bool UpdateChantier(string RefChantier, string NomChantier, string DescriptifChantier,
                                   string RefClient, string Entreprise, string Adresse,
                                   string Telephone, string Reference)
        {
            var values = new Dictionary<string, object>
            {
                {"NomChantier", NomChantier},
                {"DescriptifChantier", DescriptifChantier},
                {"RefClient", RefClient},
                {"Entreprise", Entreprise},
                {"Adresse", Adresse},
                {"Telephone", Telephone},
                {"Reference", Reference}
            };
            return UpdateRowByRef("Chantier", "RefChantier", RefChantier, values);
        }

        public bool DeleteChantier(string RefChantier)
        {
            return DeleteRowByRef("Chantier", "RefChantier", RefChantier);
        }

        // ============================================
        // MÉTHODES SPÉCIFIQUES - Forage
        // ============================================

        public bool InsertForage(string refForage, string RefChantier, string nomForage,
                                 float profondeur, string description)
        {
            var values = new Dictionary<string, object>
            {
                {"refForage", refForage},
                {"RefChantier", RefChantier},
                {"nomForage", nomForage},
                {"profondeur", profondeur},
                {"description", description}
            };
            return InsertRow("Forage", values);
        }

        public bool UpDateForage(string refForage, string nomForage, float profondeur,
                                 string description)
        {
            var values = new Dictionary<string, object>
            {
                {"nomForage", nomForage},
                {"profondeur", profondeur},
                {"description", description}
            };
            return UpdateRowByRef("Forage", "refForage", refForage, values);
        }

        public bool DeleteForage(string refForage)
        {
            return DeleteRowByRef("Forage", "refForage", refForage);
        }

        // ============================================
        // ESSAIS DE FORAGE - MÉTHODES SPÉCIFIQUES
        // ============================================

        public bool InsertEssaiForage(string refEssai, string RefChantier, string refForage,
                                      string NomEssai, DateTime DateEssai, DateTime heureEssai,
                                      string operateur, string enregistreur)
        {
            var values = new Dictionary<string, object>
            {
                {"refEssai", refEssai},
                {"RefChantier", RefChantier},
                {"refForage", refForage},
                {"NomEssai", NomEssai},
                {"DateEssai", DateEssai},
                {"heureEssai", heureEssai},
                {"operateur", operateur},
                {"enregistreur", enregistreur}
            };
            return InsertRow("EssaiForage", values);
        }

        public bool UpDateEssaiForage(string refEssai, string NomEssai, DateTime DateEssai,
                                      DateTime heureEssai, string operateur)
        {
            var values = new Dictionary<string, object>
            {
                {"NomEssai", NomEssai},
                {"DateEssai", DateEssai},
                {"heureEssai", heureEssai},
                {"operateur", operateur}
            };
            return UpdateRowByRef("EssaiForage", "refEssai", refEssai, values);
        }

        public bool DeleteEssaiForage(string refEssai)
        {
            return DeleteRowByRef("EssaiForage", "refEssai", refEssai);
        }

        public bool InsertMesureForage(string refEssai, int indiceMesure, float pression,
                                       float volume15, float volume30, float volume60)
        {
            var values = new Dictionary<string, object>
            {
                {"refEssai", refEssai},
                {"indiceMesure", indiceMesure},
                {"pression", pression},
                {"volume15", volume15},
                {"volume30", volume30},
                {"volume60", volume60}
            };
            return InsertRow("MesureForage", values);
        }

        public bool UpdateMesureForage(string refEssai, int indiceMesure, float pression,
                                       float volume15, float volume30, float volume60)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = "UPDATE [MesureForage] SET [pression]=@pression, [volume15]=@volume15, [volume30]=@volume30, [volume60]=@volume60 WHERE [refEssai]=@refEssai AND [indiceMesure]=@indiceMesure";
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@refEssai", refEssai);
                    command.Parameters.AddWithValue("@indiceMesure", indiceMesure);
                    command.Parameters.AddWithValue("@pression", pression);
                    command.Parameters.AddWithValue("@volume15", volume15);
                    command.Parameters.AddWithValue("@volume30", volume30);
                    command.Parameters.AddWithValue("@volume60", volume60);
                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur mise à jour mesure forage : {ex.Message}");
                return false;
            }
        }

        public bool DeleteMesureForage(string refEssai, int indiceMesure)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = "DELETE FROM [MesureForage] WHERE [refEssai]=@refEssai AND [indiceMesure]=@indiceMesure";
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@refEssai", refEssai);
                    command.Parameters.AddWithValue("@indiceMesure", indiceMesure);
                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur suppression mesure forage : {ex.Message}");
                return false;
            }
        }

        // ============================================
        // MÉTHODES SPÉCIFIQUES - Sonde
        // ============================================

        public bool InsertSonde(string refSonde, string nomSonde, string typeSonde,
                                float volSonde, float precisVolSonde)
        {
            var values = new Dictionary<string, object>
            {
                {"refSonde", refSonde},
                {"nomSonde", nomSonde},
                {"typeSonde", typeSonde},
                {"volSonde", volSonde},
                {"precisVolSonde", precisVolSonde}
            };
            return InsertRow("Sonde", values);
        }

        public bool UpdateSonde(string refSonde, string nomSonde, string typeSonde,
                                float volSonde, float precisVolSonde)
        {
            var values = new Dictionary<string, object>
            {
                {"nomSonde", nomSonde},
                {"typeSonde", typeSonde},
                {"volSonde", volSonde},
                {"precisVolSonde", precisVolSonde}
            };
            return UpdateRowByRef("Sonde", "refSonde", refSonde, values);
        }

        public bool DeleteSonde(string refSonde)
        {
            return DeleteRowByRef("Sonde", "refSonde", refSonde);
        }

        // ============================================
        // ESSAIS D'EXPANSION - MÉTHODES SPÉCIFIQUES
        // ============================================

        public bool InsertEssaiExpansion(string refEssai, string refSonde, string NomEssai,
                                         DateTime DateEssai, DateTime heureEssai, int classPrecis,
                                         float difPresEauAir, float hauteurCpv,
                                         float a0, float a1, float a2, float a3)
        {
            var values = new Dictionary<string, object>
            {
                {"refEssai", refEssai},
                {"refSonde", refSonde},
                {"NomEssai", NomEssai},
                {"DateEssai", DateEssai},
                {"heureEssai", heureEssai},
                {"ClassPrecis", classPrecis},
                {"difPresEauAir", difPresEauAir},
                {"hauteurCpv", hauteurCpv},
                {"A0", a0},
                {"A1", a1},
                {"A2", a2},
                {"A3", a3}
            };
            return InsertRow("EssaiExpansion", values);
        }

        public bool UpDateEssaiExpansion(string refEssai, string NomEssai, DateTime DateEssai,
                                         float modElastique, float modElastiqueNf, float coefPoisson)
        {
            var values = new Dictionary<string, object>
            {
                {"NomEssai", NomEssai},
                {"DateEssai", DateEssai},
                {"modElastique", modElastique},
                {"modElastiqueNf", modElastiqueNf},
                {"coefPoisson", coefPoisson}
            };
            return UpdateRowByRef("EssaiExpansion", "refEssai", refEssai, values);
        }

        public bool DeleteEssaiExpansion(string refEssai)
        {
            return DeleteRowByRef("EssaiExpansion", "refEssai", refEssai);
        }

        public bool InsertMesureExpansion(string refEssai, int indiceMesure,
                                          float pression, float volume, float expansion,
                                          float deformation)
        {
            var values = new Dictionary<string, object>
            {
                {"refEssai", refEssai},
                {"indiceMesure", indiceMesure},
                {"pression", pression},
                {"volume", volume},
                {"expansion", expansion},
                {"deformation", deformation}
            };
            return InsertRow("MesureExpansion", values);
        }

        public bool UpdateMesureExpansion(string refEssai, int indiceMesure,
                                          float pression, float volume, float expansion,
                                          float deformation)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = "UPDATE [MesureExpansion] SET [pression]=@pression, [volume]=@volume, [expansion]=@expansion, [deformation]=@deformation WHERE [refEssai]=@refEssai AND [indiceMesure]=@indiceMesure";
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@refEssai", refEssai);
                    command.Parameters.AddWithValue("@indiceMesure", indiceMesure);
                    command.Parameters.AddWithValue("@pression", pression);
                    command.Parameters.AddWithValue("@volume", volume);
                    command.Parameters.AddWithValue("@expansion", expansion);
                    command.Parameters.AddWithValue("@deformation", deformation);
                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur mise à jour mesure expansion : {ex.Message}");
                return false;
            }
        }

        public bool DeleteMesureExpansion(string refEssai, int indiceMesure)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = "DELETE FROM [MesureExpansion] WHERE [refEssai]=@refEssai AND [indiceMesure]=@indiceMesure";
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@refEssai", refEssai);
                    command.Parameters.AddWithValue("@indiceMesure", indiceMesure);
                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur suppression mesure expansion : {ex.Message}");
                return false;
            }
        }

        // ============================================
        // ESSAIS DE RÉSISTANCE - MÉTHODES SPÉCIFIQUES
        // ============================================

        public bool InsertEssaiResistance(string refEssai, string refSonde, string NomEssai,
                                         DateTime DateEssai, DateTime heureEssai, int classPrecis,
                                         float difPresEauAir, float hauteurCpv,
                                         float a0, float a1, float a2, float a3)
        {
            var values = new Dictionary<string, object>
            {
                {"refEssai", refEssai},
                {"refSonde", refSonde},
                {"NomEssai", NomEssai},
                {"DateEssai", DateEssai},
                {"heureEssai", heureEssai},
                {"ClassPrecis", classPrecis},
                {"difPresEauAir", difPresEauAir},
                {"hauteurCpv", hauteurCpv},
                {"a0", a0},
                {"a1", a1},
                {"a2", a2},
                {"a3", a3}
            };
            return InsertRow("EssaiResistance", values);
        }

        public bool UpDateEssaiResistance(string refEssai, string NomEssai, DateTime DateEssai,
                                         float modElastique, float coefPoisson, float cohesion,
                                         float frottement)
        {
            var values = new Dictionary<string, object>
            {
                {"NomEssai", NomEssai},
                {"DateEssai", DateEssai},
                {"modElastique", modElastique},
                {"coefPoisson", coefPoisson},
                {"cohesion", cohesion},
                {"frottement", frottement}
            };
            return UpdateRowByRef("EssaiResistance", "refEssai", refEssai, values);
        }

        public bool DeleteEssaiResistance(string refEssai)
        {
            return DeleteRowByRef("EssaiResistance", "refEssai", refEssai);
        }

        public bool InsertMesureResistance(string refEssai, int indiceMesure,
                                           float pression, float volume,
                                           float contrainteRadiale, float contrainteVerticale,
                                           float deformation)
        {
            var values = new Dictionary<string, object>
            {
                {"refEssai", refEssai},
                {"indiceMesure", indiceMesure},
                {"pression", pression},
                {"volume", volume},
                {"contrainteRadiale", contrainteRadiale},
                {"contrainteVerticale", contrainteVerticale},
                {"deformation", deformation}
            };
            return InsertRow("MesureResistance", values);
        }

        public bool UpdateMesureResistance(string refEssai, int indiceMesure,
                                           float pression, float volume,
                                           float contrainteRadiale, float contrainteVerticale,
                                           float deformation)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = "UPDATE [MesureResistance] SET [pression]=@pression, [volume]=@volume, [contrainteRadiale]=@contrainteRadiale, [contrainteVerticale]=@contrainteVerticale, [deformation]=@deformation WHERE [refEssai]=@refEssai AND [indiceMesure]=@indiceMesure";
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@refEssai", refEssai);
                    command.Parameters.AddWithValue("@indiceMesure", indiceMesure);
                    command.Parameters.AddWithValue("@pression", pression);
                    command.Parameters.AddWithValue("@volume", volume);
                    command.Parameters.AddWithValue("@contrainteRadiale", contrainteRadiale);
                    command.Parameters.AddWithValue("@contrainteVerticale", contrainteVerticale);
                    command.Parameters.AddWithValue("@deformation", deformation);
                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur mise à jour mesure résistance : {ex.Message}");
                return false;
            }
        }

        public bool DeleteMesureResistance(string refEssai, int indiceMesure)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = "DELETE FROM [MesureResistance] WHERE [refEssai]=@refEssai AND [indiceMesure]=@indiceMesure";
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@refEssai", refEssai);
                    command.Parameters.AddWithValue("@indiceMesure", indiceMesure);
                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur suppression mesure résistance : {ex.Message}");
                return false;
            }
        }

        // ============================================
        // ESSAIS DE PERTE DE CHARGE - MÉTHODES SPÉCIFIQUES
        // ============================================

        public bool InsertEssaiPerteDeCharge(string refEssai, string refSonde, string NomEssai,
                                             DateTime DateEssai, DateTime heureEssai,
                                             float difPresEauAir, float hauteurCpv,
                                             float permeabilite, int classPrecis)
        {
            var values = new Dictionary<string, object>
            {
                {"refEssai", refEssai},
                {"refSonde", refSonde},
                {"NomEssai", NomEssai},
                {"DateEssai", DateEssai},
                {"heureEssai", heureEssai},
                {"difPresEauAir", difPresEauAir},
                {"hauteurCpv", hauteurCpv},
                {"permeabilite", permeabilite},
                {"ClassPrecis", classPrecis}
            };
            return InsertRow("EssaiPerteDeCharge", values);
        }

        public bool UpDateEssaiPerteDeCharge(string refEssai, string NomEssai, DateTime DateEssai,
                                             float permeabilite)
        {
            var values = new Dictionary<string, object>
            {
                {"NomEssai", NomEssai},
                {"DateEssai", DateEssai},
                {"permeabilite", permeabilite}
            };
            return UpdateRowByRef("EssaiPerteDeCharge", "refEssai", refEssai, values);
        }

        public bool DeleteEssaiPerteDeCharge(string refEssai)
        {
            return DeleteRowByRef("EssaiPerteDeCharge", "refEssai", refEssai);
        }

        public bool InsertMesurePerteDeCharge(string refEssai, int indiceMesure,
                                              float debit, float perteCharge, float gradient)
        {
            var values = new Dictionary<string, object>
            {
                {"refEssai", refEssai},
                {"indiceMesure", indiceMesure},
                {"debit", debit},
                {"perteCharge", perteCharge},
                {"gradient", gradient}
            };
            return InsertRow("MesurePerteDeCharge", values);
        }

        public bool UpdateMesurePerteDeCharge(string refEssai, int indiceMesure,
                                              float debit, float perteCharge, float gradient)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = "UPDATE [MesurePerteDeCharge] SET [debit]=@debit, [perteCharge]=@perteCharge, [gradient]=@gradient WHERE [refEssai]=@refEssai AND [indiceMesure]=@indiceMesure";
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@refEssai", refEssai);
                    command.Parameters.AddWithValue("@indiceMesure", indiceMesure);
                    command.Parameters.AddWithValue("@debit", debit);
                    command.Parameters.AddWithValue("@perteCharge", perteCharge);
                    command.Parameters.AddWithValue("@gradient", gradient);
                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur mise à jour mesure perte de charge : {ex.Message}");
                return false;
            }
        }

        public bool DeleteMesurePerteDeCharge(string refEssai, int indiceMesure)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = "DELETE FROM [MesurePerteDeCharge] WHERE [refEssai]=@refEssai AND [indiceMesure]=@indiceMesure";
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@refEssai", refEssai);
                    command.Parameters.AddWithValue("@indiceMesure", indiceMesure);
                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur suppression mesure perte de charge : {ex.Message}");
                return false;
            }
        }

        // ============================================
        // MÉTHODES SPÉCIFIQUES - Sol
        // ============================================

        public bool InsertSol(string refSol, string nomSol, string classe, string famille)
        {
            var values = new Dictionary<string, object>
            {
                {"refSol", refSol},
                {"nomSol", nomSol},
                {"classe", classe},
                {"famille", famille}
            };
            return InsertRow("Sol", values);
        }

        public bool UpdateSol(string refSol, string nomSol, string classe, string famille)
        {
            var values = new Dictionary<string, object>
            {
                {"nomSol", nomSol},
                {"classe", classe},
                {"famille", famille}
            };
            return UpdateRowByRef("Sol", "refSol", refSol, values);
        }

        public bool DeleteSol(string refSol)
        {
            return DeleteRowByRef("Sol", "refSol", refSol);
        }
    }
}