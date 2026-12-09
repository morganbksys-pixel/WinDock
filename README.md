# WinDock

Vos applications et dossiers favoris, à portée de clic dans un dock discret pour Windows.

**[Installer WinDock 0.0.22 pour Windows x64](https://github.com/morganbksys-pixel/WinDock/releases/download/v0.0.22/WinDock-0.0.22-Setup-win-x64.exe)**. Lancez le fichier téléchargé. Il installe WinDock pour votre compte dans `%LocalAppData%\Programs\WinDock` et ajoute un raccourci au menu Démarrer.

![Aperçu du dock par défaut avec navigateur, messagerie, dossiers et corbeille Windows](docs/images/dock.png)

**[Notes de version de WinDock 0.0.22](https://github.com/morganbksys-pixel/WinDock/releases/tag/v0.0.22)**

- **[ZIP portable — WinDock-0.0.22-win-x64.zip](https://github.com/morganbksys-pixel/WinDock/releases/download/v0.0.22/WinDock-0.0.22-win-x64.zip)** : décompressez-le et gardez tous ses fichiers ensemble. Le runtime .NET est inclus.

## Vos raccourcis, à votre façon

- **Ajoutez vos favoris** depuis le catalogue des applications classiques et Microsoft Store, ou déposez vos documents, raccourcis et dossiers depuis l’Explorateur.
- **Organisez le dock** par glisser-déposer : utilisez des séparateurs ou glissez une icône sur une autre pour créer un groupe dépliable. Double-cliquez sur son titre pour le renommer.
- **Gardez votre écran dégagé** avec le masquage automatique ; survolez la petite barre pour retrouver le dock, ou choisissez de le garder visible.
- **Choisissez le thème** dans **Réglages → Apparence** : Clair, Sombre ou Automatique pour suivre le thème des applications Windows.
- **Ajustez la taille des icônes** dans **Réglages → Apparence**. Petite, Standard ou Grande : l’aperçu et le dock suivent immédiatement votre choix.
- **Choisissez sa place** sur un bord ou dans un coin de l’écran, avec une ouverture horizontale ou verticale depuis ce coin.
- **Retrouvez les applications ouvertes non épinglées** en activant cette section dans **Réglages → Apparence**. Un clic droit sur une application de la section permet de l’épingler au dock.
- **Retrouvez vos fenêtres de l’Explorateur Windows** depuis son icône fixe. Activez-la dans **Réglages → Apparence → Afficher l’Explorateur Windows**.
- **Repérez les applications actives** grâce au point vert, même sans fenêtre ouverte, et demandez la fermeture de leurs fenêtres depuis le clic droit. L’Explorateur Windows n’affiche pas ce point ; son menu propose **Redémarrer l’Explorateur Windows…**, avec confirmation.

Au premier lancement, WinDock prépare votre navigateur, votre messagerie, votre dossier personnel, Téléchargements et Documents, puis affiche les icônes fixes de l’Explorateur et de la corbeille selon leur disponibilité. Sur un dock existant, le réglage de l’icône fixe de l’Explorateur est désactivé au départ et les raccourcis déjà épinglés sont conservés. **Réglages → Général → Restaurer le dock par défaut…** prépare la même sélection et l’applique après confirmation. La messagerie utilise l’application associée à mailto lorsqu’elle est identifiable, sans ouvrir de nouveau message.

![Exemple de groupe déplié avec des applications](docs/images/group.png)

## Démarrer en trois étapes

1. **Lancez l’installateur** et choisissez **Lancer WinDock** à la fin. Pour une mise à jour, quittez d’abord le dock puis lancez le nouvel installateur.
2. **Ajoutez vos applications** avec **Clic droit sur le fond du dock → Ajouter une application…**, ou glissez vos raccourcis sur le dock.
3. **Personnalisez-le** avec le bouton engrenage **Réglages** dans le dock : bord ou coin, orientation, écran, opacité, masquage automatique et corbeille.

Même quand le dock est masqué, **Ctrl + Alt + D** bascule le masquage automatique et **Ctrl + Alt + P** ouvre les réglages. Les deux combinaisons peuvent être modifiées ou désactivées dans **Réglages → Clavier**.

En mode **Coin**, un petit point bleu marque le coin choisi de la zone disponible, hors de la barre des tâches Windows. En bas, il se place donc au-dessus de celle-ci. Le point et sa zone d’activation se repositionnent automatiquement lorsque la barre des tâches est déplacée ou redimensionnée. Il reste visible à opacité constante tant que le dock est masqué, puis s’estompe à l’ouverture et réapparaît à la fermeture, hors plein écran. Si une application recouvre le repère ou le dock, WinDock le ramène devant elle sans prendre le focus. Survolez-le pendant **300 ms** pour retrouver le dock ; sa première icône reste près du coin et les suivantes se déploient vers l’intérieur. Le dock ouvert évite la barre des tâches, et le passage entre le repère et les icônes le maintient visible. Les placements existants sont conservés lors d’une mise à jour.

Près des boutons de fenêtre, activez **Réglages → Emplacement → Coin → Exiger le coin exact** : visez le **point bleu pendant 300 ms**. Une petite zone précise englobe le point et l’extrémité du coin de la zone disponible, en suivant le zoom de l’écran. Survoler le reste du repère ne l’ouvre plus. Si la barre des tâches se masque automatiquement, le point suit la zone disponible signalée par Windows, qui peut alors aller jusqu’au bord de l’écran.

Pour retourner la rangée en mode **Coin**, activez **Réglages → Emplacement → Coin → Inverser l’ordre des icônes**. Les séparateurs, les tuiles de groupes, l’Explorateur et la corbeille changent aussi de côté. Ce choix est mémorisé pour tous les coins et orientations, sans modifier l’ordre du mode Bord.

Les réglages sont répartis en cinq onglets : **Emplacement** pour l’écran, les bords et les coins ; **Apparence** pour le masquage, la corbeille et l’opacité ; **Général** pour le démarrage et la restauration du dock ; **Clavier** pour les raccourcis, et **Menus** pour choisir les commandes du clic droit. La fenêtre est redimensionnable, avec un bouton Terminer toujours accessible.

[Aperçu des nouveaux réglages](docs/images/settings.png)

Un clic lance une application ou retrouve sa fenêtre ouverte ; si plusieurs fenêtres sont reconnues, choisissez celle à afficher. Le clic droit permet aussi de **Lancer à nouveau**. Faites glisser une icône pour la déplacer ; pour la retirer, sortez-la du dock jusqu’à voir la corbeille rouge. Vos fichiers d’origine sont conservés.

Les applications classiques ajoutées depuis le catalogue Windows, comme Firefox, sont reconnues par leur exécutable réel lorsque leurs processus ne fournissent pas d’identifiant Windows. Les entrées existantes en bénéficient sans nouvel ajout.

Un clic droit sur le fond du dock ou sur l’engrenage ouvre le menu général. Pour créer une copie à côté d’un séparateur, faites un clic droit dessus et choisissez **Dupliquer le séparateur**. Le menu de la corbeille propose **Vider la corbeille…** (grisé si elle est vide) et **Masquer du dock**. Pour la réafficher, activez **Réglages → Apparence → Afficher la corbeille**.

Un clic sur l’icône fixe de l’Explorateur l’ouvre directement si aucune fenêtre n’est ouverte. Si des fenêtres existent, le menu permet d’en retrouver une ou de choisir **Nouvelle fenêtre**. Le clic droit propose **Redémarrer l’Explorateur Windows…**, avec confirmation, et **Masquer du dock**.

## Pour aller plus loin

- [Guide d’utilisation](docs/UTILISATION.md) : raccourcis, réglages, mises à jour et limites.
- [Développement et publication](docs/DEVELOPPEMENT.md) : compiler, tester et produire les livrables.

WinDock fonctionne sur **Windows 10/11 x64**, sans installation de .NET ni droits administrateur. L’exécutable n’est pas signé. Vos réglages et raccourcis sont conservés séparément dans `%LocalAppData%\WinDock`, y compris lors d’une mise à jour.
