# MetaDataStringEditor

Outil Windows permettant de consulter, rechercher et modifier les chaînes de caractères présentes dans un fichier Unity IL2CPP `global-metadata.dat`.

## Langue

L’interface de cette version est traduite en français.

## Fonctionnalités

- Ouvrir un fichier `global-metadata.dat`.
- Afficher les chaînes de caractères trouvées dans le fichier.
- Rechercher une chaîne.
- Modifier une chaîne, annuler une modification ou rétablir sa valeur d’origine.
- Enregistrer le résultat dans un nouveau fichier avec **Enregistrer sous**.

## Utilisation

1. Lancez `MetaDataStringEditor.exe`.
2. Cliquez sur **Charger** et sélectionnez votre fichier `global-metadata.dat`.
3. Saisissez un texte dans la barre de recherche et cliquez sur **Suivant**.
4. Double-cliquez sur une ligne, ou utilisez le clic droit puis **Modifier**.
5. Modifiez le texte, puis cliquez sur **Enregistrer**.
6. Utilisez **Enregistrer sous** pour créer le fichier modifié.

**Important :** conservez toujours une copie de sauvegarde du fichier original. Le logiciel écrit le résultat dans un nouveau fichier afin de ne pas écraser directement l’original.

## Compilation

Le projet utilise C# Windows Forms et .NET Framework 4.7.1. Il peut être compilé avec Visual Studio ou MSBuild sur Windows.

Une compilation automatique est également configurée avec GitHub Actions. Après l’exécution réussie du workflow, le fichier `MetaDataStringEditor.exe` est disponible dans l’artefact de compilation.

## À propos du format

Dans un fichier `global-metadata.dat`, les chaînes sont référencées par une table contenant leurs longueurs et leurs décalages. Cet outil met à jour ces références et les données des chaînes lors de l’enregistrement.

## Référence

Le fonctionnement du format a été étudié à partir du projet [Il2CppDumper](https://github.com/Perfare/Il2CppDumper).
