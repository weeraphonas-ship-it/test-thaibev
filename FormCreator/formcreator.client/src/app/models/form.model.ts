export class FormChoiceViewModel {
  seq: number | null = null;
  choiceText: string | null = null;
}

export class FormViewModel {
  id: number | null = null;
  seq: number | null = null;
  formName: string | null = null;
  seletedChoiceSeq: number | null = null;
  modifiedTime: string | null = null;
  choices: FormChoiceViewModel[] = [];
}

export class QueryFormListResult extends FormViewModel {}

export class CreateFormParam extends FormViewModel {}

export class DeleteFormParam {
  id: number | null = null;
  modifiedTime: string | null = null;
}