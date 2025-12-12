using System;
using System.Diagnostics; // ca c'est pour le chrono (Bonus1)

namespace SudokuProject
{
    class JeuSudoku
    {
        // la grille de jeu, (les 0 c'est les cases vides)
        private int[,] grille = new int[9, 9]
        {
            {1, 5, 0, 0, 0, 0, 0, 9, 7},
            {0, 0, 0, 6, 0, 0, 0, 0, 0},
            {3, 0, 0, 0, 0, 0, 2, 0, 0},
            {0, 0, 0, 0, 8, 0, 0, 0, 6},
            {0, 0, 7, 0, 0, 0, 5, 0, 0},
            {0, 4, 0, 0, 3, 0, 0, 0, 0},
            {6, 0, 2, 0, 0, 0, 0, 0, 3},
            {0, 0, 0, 0, 0, 9, 0, 0, 0},
            {9, 8, 0, 0, 0, 0, 0, 6, 1}
        };

        // je garde une copie de la grille du debut pour savoir quelles cases sont fixes
        private int[,] grilleDepart;

        // BONUS2 : Compteur de coups pour le score
        public int nbCoups = 0;

        public JeuSudoku()
        {
            // je clone la grille pour garder l'originale en memoire sinon ca bug 
            grilleDepart = (int[,])grille.Clone();
        }

        // BONUS3 : fonction pour tout remettre a zero sans relancer le prog
        public void ResetGame()
        {
            grille = (int[,])grilleDepart.Clone();
            nbCoups = 0; // on remet le compteur a 0 aussi
            Console.WriteLine("La partie a été recommencée !");
        }

        public void AfficherGrille()
        {
            Console.WriteLine("\n   --- SUDOKU ---");
            Console.WriteLine("    1 2 3   4 5 6   7 8 9"); 
            Console.WriteLine("  +-------+-------+-------+");

            for (int i = 0; i < 9; i++)
            {
                Console.Write((i + 1) + " | "); 

                for (int j = 0; j < 9; j++)
                {
                    // BONUS4 : Couleurs pour différencier chiffres fixes et joueur
                    if (grille[i, j] == 0)
                    {
                        Console.Write(". ");
                    }
                    else
                    {
                        // si c'est un chiffre de depart, je le met en verre
                        if (grilleDepart[i, j] != 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Write(grille[i, j] + " ");
                        }
                        // sinon c'est moi qui l'ai mis, donc Jaune
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write(grille[i, j] + " ");
                        }
                        // faut remettre la couleur normale apres
                        Console.ResetColor();
                    }

                    // separateur vertical
                    if ((j + 1) % 3 == 0) Console.Write("| ");
                }
                Console.WriteLine();

                // separateur horizontal toutes les 3 lignes
                if ((i + 1) % 3 == 0)
                    Console.WriteLine("  +-------+-------+-------+");
            }
        }

        // verif si on a le droit de poser le chiffre
        public bool VerifCoup(int ligne, int col, int chiffre)
        {
            // verif ligne et colonne
            for (int k = 0; k < 9; k++)
            {
                if (grille[ligne, k] == chiffre) return false; 
                if (grille[k, col] == chiffre) return false; 
            }

            // verif du carré 3x3, formule standard
            int startRow = (ligne / 3) * 3;
            int startCol = (col / 3) * 3;

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (grille[startRow + i, startCol + j] == chiffre)
                        return false;
                }
            }
            return true;
        }

        public bool Jouer(int ligne, int col, int chiffre)
        {
            // on verifie si c'est une case de base
            if (grilleDepart[ligne, col] != 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Erreur: Impossible de faire la modification dans la case de départ.");
                Console.ResetColor();
                return false;
            }

            if (VerifCoup(ligne, col, chiffre))
            {
                grille[ligne, col] = chiffre;
                nbCoups++; // BONUS : j'augmente le compteur de coups
                return true;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Le Coup est invalide !");//deja present sur ligne/colonne/carré)
                Console.ResetColor();
                return false;
            }
        }

          public bool EstFini()
        {
            foreach (int cell in grille)
            {
                if (cell == 0) return false; // si ya encore un 0 c'est pas fini
            }
            return true;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            JeuSudoku jeu = new JeuSudoku();
            bool continuer = true;

            // BONUS : J'ai mis un Timer pour voir le temps ecoulé
            Stopwatch chrono = new Stopwatch();
            chrono.Start();

            while (continuer)
            {
                // BONUS5 : Console.Clear() pour que ca fasse plus propre a l'affichage
                Console.Clear();

                // j'affiche mes stats en haut
                Console.WriteLine("Temps de jeu : " + chrono.Elapsed.Minutes + " min " + chrono.Elapsed.Seconds + " sec");
                Console.WriteLine("Nombre de coups : " + jeu.nbCoups); // affichage du bonus compteur

                jeu.AfficherGrille();

                if (jeu.EstFini())
                {
                    chrono.Stop();
                    Console.WriteLine("\nCongratulations ! Vous avez terminé la grille.");
                    Console.WriteLine("Temps final: " + chrono.Elapsed.Minutes + "m " + chrono.Elapsed.Seconds + "s");
                    break;
                }

                Console.WriteLine("\nEntrez: une ligne une colonne une valeur (ex: 1 2 5)");
                Console.WriteLine("Ou tapez 'q' pour quitter, 'r' pour recommencer.");
                Console.Write("Votre choix : ");
                
                string input = Console.ReadLine();

                // securité si l'utilisateur met rien
                if (string.IsNullOrWhiteSpace(input)) continue;

                if (input == "q")
                {
                    continuer = false;
                    break;
                }

                // BONUS : gestion du Reset si on tape 'r'
                if (input == "r")
                {
                    jeu.ResetGame();
                    chrono.Restart(); // je remet le chrono a zero aussi
                    continue; 
                }

                try
                {
                    string[] parties = input.Split(' ');

                    if (parties.Length == 3)
                    {
                        // je converti et j'enleve 1 car le tableau commence a 0
                        int lig = int.Parse(parties[0]) - 1;
                        int col = int.Parse(parties[1]) - 1;
                        int val = int.Parse(parties[2]);

                        if (lig >= 0 && lig < 9 && col >= 0 && col < 9 && val >= 1 && val <= 9)
                        {
                            bool resultat = jeu.Jouer(lig, col, val);
                            if (!resultat)
                            {
                                // petite pause pour laisser le temps de lire l'erreur rouge
                                Console.WriteLine("Appuyez sur Entrée...");
                                Console.ReadLine();
                            }
                        }
                        else
                        {
                            Console.WriteLine(" Tapez les chiffres doivent etre entre 1 et 9.");
                            Console.ReadLine();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Il faut 3 chiffres espaces."); //si le format est incorrect 
                        Console.ReadLine();
                    }
                }
                catch
                {
            Console.WriteLine("Tapez des chiffres .");
            Console.ReadLine();
            }
            }

            Console.WriteLine("Merci d'avoir joué !");
            Console.ReadKey();
        }
    }
}