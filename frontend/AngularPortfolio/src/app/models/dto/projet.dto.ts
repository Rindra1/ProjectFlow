import { LienDto } from "./lien.dto"

export interface ProjetDto {
    IdProjet : number
    resumerProjet : string
    titreProjet : string
    detailProjet : string
    imageProjet : string
    imageProjet1 : string
    imageProjet2 : string
    stack : string
    lien : string
    fonctionnalite : string

    Liens : LienDto[]
}
